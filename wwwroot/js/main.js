function configurarOlhinho(idIcone, idInput) {
    const icone = document.getElementById(idIcone);
    const input = document.getElementById(idInput);

    if (!icone || !input) return;

    icone.addEventListener('click', function () {
        const tipoAtual = input.getAttribute('type');
        const novoTipo = tipoAtual === 'password' ? 'text' : 'password';
        input.setAttribute('type', novoTipo);
    });
}