// Setas dos carrosséis: rolam a pista e somem quando não há mais para onde ir
document.querySelectorAll('[data-carrossel]').forEach(function (carrossel) {
    var pista = carrossel.querySelector('.carrossel-pista');
    var setaEsq = carrossel.querySelector('[data-seta="-1"]');
    var setaDir = carrossel.querySelector('[data-seta="1"]');

    function atualizarSetas() {
        var fim = pista.scrollWidth - pista.clientWidth - 2;
        setaEsq.hidden = pista.scrollLeft <= 2;
        setaDir.hidden = pista.scrollLeft >= fim;
    }

    [setaEsq, setaDir].forEach(function (seta) {
        seta.addEventListener('click', function () {
            var direcao = Number(seta.dataset.seta);
            pista.scrollBy({ left: direcao * pista.clientWidth * 0.8 });
        });
    });

    pista.addEventListener('scroll', atualizarSetas, { passive: true });
    window.addEventListener('resize', atualizarSetas);
    atualizarSetas();
});