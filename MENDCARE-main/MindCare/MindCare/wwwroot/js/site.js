(() => {
    const app = document.querySelector(".app-shell");
    if (!app) return;

    const authenticated = app.dataset.authenticated === "true";
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    const toast = document.querySelector("#toast-message");
    const installButton = document.querySelector("#install-app");
    let selectedMood = "";
    let toastTimer;
    let installPrompt;

    const showToast = (message) => {
        toast.textContent = message;
        toast.classList.add("is-visible");
        window.clearTimeout(toastTimer);
        toastTimer = window.setTimeout(() => toast.classList.remove("is-visible"), 3600);
    };

    const api = async (path, options = {}) => {
        const headers = new Headers(options.headers || {});
        if (options.body) headers.set("Content-Type", "application/json");
        if (token) headers.set("RequestVerificationToken", token);

        const response = await fetch(path, {
            ...options,
            headers,
            credentials: "same-origin"
        });

        if (response.status === 401 || response.status === 403) {
            throw new Error("Sua sessão não está ativa. Entre na sua conta para continuar.");
        }

        if (!response.ok) {
            const problem = await response.json();
            const detail = problem.detail || Object.values(problem.errors || {}).flat().join(" ");
            throw new Error(detail || "Não foi possível concluir a solicitação.");
        }

        return response.status === 204 ? null : response.json();
    };

    const handleError = (error) => {
        showToast(error instanceof Error ? error.message : "Ocorreu um erro inesperado.");
    };

    if (installButton) {
        const isInstalled = window.matchMedia("(display-mode: standalone)").matches
            || window.navigator.standalone === true;
        const isIos = /iphone|ipad|ipod/i.test(window.navigator.userAgent);

        installButton.hidden = isInstalled;

        window.addEventListener("beforeinstallprompt", (event) => {
            event.preventDefault();
            installPrompt = event;
            installButton.hidden = false;
        });

        installButton.addEventListener("click", async () => {
            if (installPrompt) {
                await installPrompt.prompt();
                const choice = await installPrompt.userChoice;
                if (choice.outcome === "accepted") installButton.hidden = true;
                installPrompt = null;
                return;
            }

            if (isIos) {
                showToast("No menu Compartilhar do Safari, escolha “Adicionar à Tela de Início”.");
            } else {
                showToast("Use o menu do navegador e escolha “Instalar MindCare” ou “Adicionar à tela inicial”.");
            }
        });

        window.addEventListener("appinstalled", () => {
            installButton.hidden = true;
            showToast("MindCare foi instalado neste dispositivo.");
        });
    }

    const formatDate = (value) => new Date(value).toLocaleDateString("pt-BR", {
        day: "numeric",
        month: "long",
        year: "numeric"
    });

    const moodDetails = {
        "Muito bem": { score: 5, face: "😊", color: "#e5a078", description: "Uma sensação positiva e acolhedora." },
        "Bem": { score: 4, face: "🙂", color: "#dfbf70", description: "Você se sente bem neste momento." },
        "Normal": { score: 3, face: "😐", color: "#a6b27d", description: "Um momento estável, do seu jeito." },
        "Um pouco desanimado": { score: 2, face: "🙁", color: "#84b5af", description: "Tudo bem reconhecer um dia mais difícil." },
        "Não estou em um bom dia": { score: 1, face: "😞", color: "#8199b7", description: "Você merece cuidado, sem pressa." }
    };

    const moodScore = (mood) => moodDetails[mood]?.score ?? 1;
    const moodFace = (mood) => moodDetails[mood]?.face ?? "☻";

    const updateMoodThermometers = (mood, { saved = false, date = null } = {}) => {
        const details = moodDetails[mood];
        const score = details?.score ?? 0;
        const state = saved ? "saved" : details ? "preview" : "empty";

        document.querySelectorAll("[data-mood-meter]").forEach((meter) => {
            meter.dataset.state = state;
            meter.dataset.value = String(score);
            meter.style.setProperty("--mood-level", String(score || 3));
            meter.style.setProperty("--mood-color", details?.color ?? "#a9b69f");
            meter.setAttribute("aria-valuenow", String(score));
            meter.setAttribute("aria-valuetext", details ? `${mood}${saved ? ", último check-in salvo" : ", prévia"}: ${details.description}` : "Nenhum check-in registrado");
            meter.querySelector("[data-mood-meter-face]").textContent = details?.face ?? "♡";
            meter.querySelector("[data-mood-meter-label]").textContent = mood || "Ainda sem check-in";
            meter.querySelector("[data-mood-meter-note]").textContent = details?.description
                ?? "Escolha como está se sentindo hoje.";
            meter.querySelector("[data-mood-meter-date]").textContent = saved && date
                ? `Último registro: ${formatDate(date)}`
                : saved ? "Último check-in salvo." : details ? "Prévia — salve para registrar este sentimento." : "";
        });
    };

    const renderChart = (items, targetId) => {
        const chart = document.getElementById(targetId);
        chart.replaceChildren();
        const recent = [...items].sort((a, b) => new Date(a.date) - new Date(b.date)).slice(-7);

        if (recent.length === 0) {
            const empty = document.createElement("p");
            empty.className = "empty-state";
            empty.textContent = "Seus registros aparecerão aqui.";
            chart.append(empty);
            return;
        }

        recent.forEach((item) => {
            const wrap = document.createElement("div");
            wrap.className = "chart-bar-wrap";
            const bar = document.createElement("div");
            bar.className = "chart-bar";
            bar.style.height = `${Math.max(10, moodScore(item.mood) * 20)}%`;
            bar.style.background = moodDetails[item.mood]?.color ?? "linear-gradient(180deg, #a5b395, #74886d)";
            bar.title = `${item.mood} · ${formatDate(item.date)}`;
            bar.setAttribute("aria-label", bar.title);
            const label = document.createElement("span");
            label.className = "chart-label";
            label.textContent = new Date(item.date).toLocaleDateString("pt-BR", { weekday: "short" }).replace(".", "");
            wrap.append(bar, label);
            chart.append(wrap);
        });
    };

    const renderDashboard = (data, moods) => {
        const average = data.averageMood;
        const latestMood = moods[0];
        updateMoodThermometers(latestMood?.mood ?? "", latestMood
            ? { saved: true, date: latestMood.date }
            : {});
        document.querySelector("#average-mood").textContent = average == null ? "—" : average.toFixed(1).replace(".", ",");
        document.querySelector("#evolution-average").textContent = average == null ? "—" : average.toFixed(1).replace(".", ",");
        document.querySelector("#mood-summary").textContent = average == null
            ? "Faça seu primeiro check-in e acompanhe sua jornada."
            : `${data.recentMoods.length} registro(s) nos últimos 7 dias.`;
        document.querySelector("#goal-progress").textContent = `${data.completedGoals} de ${data.totalGoals}`;
        document.querySelector("#goal-progress-bar").style.width = data.totalGoals
            ? `${Math.round(data.completedGoals / data.totalGoals * 100)}%`
            : "0%";

        const list = document.querySelector("#dashboard-goals");
        list.replaceChildren();
        if (data.goals.length === 0) {
            const empty = document.createElement("li");
            empty.className = "empty-state";
            empty.textContent = "Adicione uma meta para começar.";
            list.append(empty);
        } else {
            data.goals.slice(0, 3).forEach((goal) => {
                const row = document.createElement("li");
                if (goal.status === "Concluída") row.classList.add("done");
                row.textContent = goal.description;
                list.append(row);
            });
        }

        renderChart(data.recentMoods, "mood-chart");
        renderChart(data.recentMoods, "evolution-chart");
        renderMoodHistory(data.recentMoods);
        renderGoals(data.goals);
        document.querySelector("#goals-summary").textContent = `${data.completedGoals} conquista(s)`;
    };

    const renderJournal = (items) => {
        const list = document.querySelector("#journal-list");
        list.replaceChildren();
        if (items.length === 0) {
            const empty = document.createElement("p");
            empty.className = "empty-state";
            empty.textContent = "Suas anotações aparecerão aqui.";
            list.append(empty);
            return;
        }

        items.forEach((item) => {
            const card = document.createElement("article");
            card.className = "entry-card";
            const date = document.createElement("time");
            date.dateTime = item.date;
            date.textContent = formatDate(item.date);
            const entry = document.createElement("p");
            entry.textContent = item.entry;
            card.append(date, entry);
            list.append(card);
        });
    };

    const renderMoodHistory = (items) => {
        const list = document.querySelector("#mood-history");
        list.replaceChildren();
        if (items.length === 0) {
            const empty = document.createElement("p");
            empty.className = "empty-state";
            empty.textContent = "Seus registros aparecerão aqui.";
            list.append(empty);
            return;
        }

        [...items].reverse().forEach((item) => {
            const card = document.createElement("article");
            card.className = "entry-card";
            const date = document.createElement("time");
            date.dateTime = item.date;
            date.textContent = formatDate(item.date);
            const entry = document.createElement("p");
            entry.textContent = `${moodFace(item.mood)}  ${item.mood}${item.note ? ` · ${item.note}` : ""}`;
            card.append(date, entry);
            list.append(card);
        });
    };

    const renderGoals = (items) => {
        const list = document.querySelector("#goal-list");
        list.replaceChildren();
        if (items.length === 0) {
            const empty = document.createElement("p");
            empty.className = "empty-state";
            empty.textContent = "Suas metas aparecerão aqui.";
            list.append(empty);
            return;
        }

        items.forEach((goal) => {
            const row = document.createElement("article");
            row.className = `goal-item${goal.status === "Concluída" ? " is-complete" : ""}`;
            const toggle = document.createElement("button");
            toggle.className = "goal-toggle";
            toggle.type = "button";
            toggle.setAttribute("aria-label", `${goal.status === "Concluída" ? "Reabrir" : "Concluir"} meta: ${goal.description}`);
            toggle.textContent = goal.status === "Concluída" ? "✓" : "";
            toggle.addEventListener("click", async () => {
                try {
                    await api(`/api/goals/${goal.id}/complete`, { method: "PUT" });
                    await refreshData();
                } catch (error) {
                    handleError(error);
                }
            });
            const copy = document.createElement("div");
            copy.className = "goal-copy";
            const title = document.createElement("strong");
            title.textContent = goal.description;
            const detail = document.createElement("small");
            detail.textContent = goal.dueDate
                ? `${goal.status} · até ${formatDate(goal.dueDate)}`
                : goal.status;
            copy.append(title, detail);
            row.append(toggle, copy);
            list.append(row);
        });
    };

    const refreshData = async () => {
        const [dashboard, journal, moods] = await Promise.all([
            api("/api/dashboard"),
            api("/api/journal"),
            api("/api/moods")
        ]);
        renderDashboard(dashboard, moods);
        renderJournal(journal);
        renderMoodHistory(moods);
    };

    const showScreen = (name) => {
        document.querySelectorAll(".screen").forEach((screen) => {
            screen.classList.toggle("is-visible", screen.id === `screen-${name}`);
        });
        document.querySelectorAll(".nav-item[data-screen]").forEach((button) => {
            button.classList.toggle("is-active", button.dataset.screen === name);
        });
        const screen = document.querySelector(`#screen-${name}`);
        if (screen) document.querySelector("#page-title").textContent = screen.dataset.title;
        window.scrollTo({ top: 0, behavior: "smooth" });
    };

    const initialScreen = new URLSearchParams(window.location.search).get("screen");
    if (initialScreen && document.querySelector(`#screen-${CSS.escape(initialScreen)}`)) {
        showScreen(initialScreen);
    }

    document.querySelector("#today-date").textContent = new Date().toLocaleDateString("pt-BR", {
        weekday: "long",
        day: "numeric",
        month: "long"
    });

    document.querySelectorAll(".nav-item[data-screen], [data-screen-link]").forEach((button) => {
        button.addEventListener("click", () => showScreen(button.dataset.screen || button.dataset.screenLink));
    });

    document.querySelectorAll(".mood-option").forEach((button) => {
        button.addEventListener("click", () => {
            selectedMood = button.dataset.mood;
            document.querySelectorAll(".mood-option").forEach((option) => {
                const selected = option.dataset.mood === selectedMood;
                option.classList.toggle("is-selected", selected);
                option.setAttribute("aria-pressed", String(selected));
            });
            document.querySelectorAll('input[name="mood"]').forEach((input) => {
                input.value = selectedMood;
            });
            updateMoodThermometers(selectedMood);
        });
    });

    const moodForms = ["#quick-mood-form", "#mood-form"].map((selector) => document.querySelector(selector));
    moodForms.forEach((form) => {
        form.addEventListener("submit", async (event) => {
            event.preventDefault();
            if (!selectedMood) {
                showToast("Escolha como você está se sentindo antes de salvar.");
                return;
            }
            try {
                const note = new FormData(form).get("note");
                await api("/api/moods", {
                    method: "POST",
                    body: JSON.stringify({ mood: selectedMood, note })
                });
                form.reset();
                selectedMood = "";
                document.querySelectorAll(".mood-option").forEach((option) => {
                    option.classList.remove("is-selected");
                    option.setAttribute("aria-pressed", "false");
                });
                await refreshData();
                showToast("Seu check-in foi salvo. Obrigado por compartilhar.");
            } catch (error) {
                handleError(error);
            }
        });
    });

    document.querySelector("#journal-form").addEventListener("submit", async (event) => {
        event.preventDefault();
        const form = event.currentTarget;
        const entry = new FormData(form).get("entry").toString().trim();
        if (!entry) {
            showToast("Escreva algo antes de salvar sua anotação.");
            return;
        }
        try {
            await api("/api/journal", { method: "POST", body: JSON.stringify({ entry }) });
            form.reset();
            await refreshData();
            showToast("Sua anotação foi salva com privacidade.");
        } catch (error) {
            handleError(error);
        }
    });

    document.querySelector("#goal-form").addEventListener("submit", async (event) => {
        event.preventDefault();
        const form = event.currentTarget;
        const values = new FormData(form);
        const description = values.get("description").toString().trim();
        const dueDate = values.get("dueDate").toString();
        try {
            await api("/api/goals", {
                method: "POST",
                body: JSON.stringify({ description, dueDate: dueDate || null })
            });
            form.reset();
            await refreshData();
            showToast("Meta adicionada. Um passo de cada vez.");
        } catch (error) {
            handleError(error);
        }
    });

    if (authenticated) {
        refreshData().catch(handleError);
    }
})();
