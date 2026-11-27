using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MindCare.Models;

namespace MindCare.Areas.Identity.Pages.Account;

public sealed class RegisterModel(
    UserManager<Usuario> userManager,
    SignInManager<Usuario> signInManager) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public void OnGet(string? returnUrl = null) => ReturnUrl = returnUrl;

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var user = new Usuario
        {
            UserName = Input.Email,
            Email = Input.Email,
            Nome = Input.Name.Trim()
        };
        var result = await userManager.CreateAsync(user, Input.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, TranslateIdentityError(error.Code));
            }
            return Page();
        }

        await signInManager.SignInAsync(user, isPersistent: false);
        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl! : Url.Content("~/"));
    }

    private static string TranslateIdentityError(string code) => code switch
    {
        "DuplicateEmail" or "DuplicateUserName" => "Já existe uma conta cadastrada com este e-mail.",
        "PasswordTooShort" => "A senha precisa ter pelo menos 8 caracteres.",
        "PasswordRequiresDigit" => "Inclua pelo menos um número na senha.",
        "PasswordRequiresLower" => "Inclua pelo menos uma letra minúscula na senha.",
        "PasswordRequiresUpper" => "Inclua pelo menos uma letra maiúscula na senha.",
        "PasswordRequiresNonAlphanumeric" => "Inclua pelo menos um símbolo na senha.",
        _ => "Não foi possível criar a conta. Verifique os dados e tente novamente."
    };

    public sealed class InputModel
    {
        [Required(ErrorMessage = "Informe seu nome.")]
        [StringLength(100, ErrorMessage = "Use até 100 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe seu e-mail.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe uma senha.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "A senha deve ter pelo menos 8 caracteres.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme sua senha.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "As senhas não conferem.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
