(() => {
    if ("serviceWorker" in navigator && window.isSecureContext) {
        window.addEventListener("load", () => {
            navigator.serviceWorker.register("/service-worker.js")
                .catch((error) => console.error("MindCare offline support could not be enabled.", error));
        });
    }
})();
