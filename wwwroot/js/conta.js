// Botão do olho: alterna entre mostrar e esconder a senha
document.querySelectorAll('.botao-olho').forEach(function (botao) {
    botao.addEventListener('click', function () {
        var campo = document.getElementById(botao.dataset.alvo);
        campo.type = campo.type === 'password' ? 'text' : 'password';
    });
});

// Validação visual do cadastro (o servidor valida tudo de novo)
var formularioCadastro = document.querySelector('.cartao-cadastro');

if (formularioCadastro) {
    var campoSenha = document.getElementById('Senha');
    var campoConfirmar = document.getElementById('ConfirmarSenha');
    var avisoConfirmar = formularioCadastro.querySelector('[data-valmsg-for="ConfirmarSenha"]');

    formularioCadastro.addEventListener('submit', function (evento) {
        if (campoSenha.value !== campoConfirmar.value) {
            evento.preventDefault();
            avisoConfirmar.textContent = 'As senhas não coincidem.';
            campoConfirmar.focus();
        }
    });

    campoConfirmar.addEventListener('input', function () {
        avisoConfirmar.textContent = '';
    });
}