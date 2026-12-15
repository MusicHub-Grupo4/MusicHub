document.addEventListener("DOMContentLoaded", () => {

    const playerContainer = document.getElementById("playerMusicHub");
    const audio = document.getElementById("audioMusicHub");
    const btnPlay = document.getElementById("btnPlay");
    const btnAnterior = document.getElementById("btnAnterior");
    const btnProxima = document.getElementById("btnProxima");

    const titulo = document.getElementById("playerTitulo");
    const artista = document.getElementById("playerArtista");
    const capa = document.getElementById("playerCapa");

    const barra = document.getElementById("barraProgresso");
    const tempoAtual = document.getElementById("tempoAtual");
    const duracao = document.getElementById("duracaoMusica");
    const volume = document.getElementById("controleVolume");

    if (!audio || !playerContainer) return;

    let fila = [];
    let indiceAtual = -1;

    audio.volume = 0.7;

    function formatarTempo(segundos) {
        if (!Number.isFinite(segundos)) return "0:00";

        const minutos = Math.floor(segundos / 60);
        const resto = Math.floor(segundos % 60);

        return `${minutos}:${String(resto).padStart(2, "0")}`;
    }

    function normalizarUrl(url) {
        if (!url) return "";

        return url
            .replace(/^~\//, "/")
            .replace(/^\/+/, "/");
    }

    function destacarFaixaAtiva() {
        const tracks = document.querySelectorAll(".track");
        tracks.forEach((t, idx) => {
            t.classList.toggle("active", idx === indiceAtual);
        });
    }

    async function reproduzir(index) {
        if (index < 0 || index >= fila.length) return;

        indiceAtual = index;
        const musica = fila[indiceAtual];

        audio.src = normalizarUrl(musica.audio);

        titulo.textContent = musica.titulo;
        artista.textContent = musica.artista;
        capa.src = musica.capa || "/imgs/capa-padrao.png";

        destacarFaixaAtiva();

        try {
            await audio.play();
        } catch (erro) {
            btnPlay.textContent = "▶";
            console.error("Não foi possível reproduzir a música:", erro);
        }
    }

    // Play e pause
    btnPlay.addEventListener("click", async () => {
        if (!audio.src) {
            if (fila.length > 0) {
                await reproduzir(0);
            }
            return;
        }

        if (audio.paused) {
            try {
                await audio.play();
            } catch (erro) {
                console.error(erro);
            }
        } else {
            audio.pause();
        }
    });

    // Confirmação de que a música está tocando: exibe a barra e atualiza o botão
    audio.addEventListener("play", () => {
        btnPlay.textContent = "⏸";
        playerContainer.classList.add("ativo");
        document.body.classList.add("player-visivel");
    });

    audio.addEventListener("pause", () => {
        btnPlay.textContent = "▶";
    });

    // Música anterior
    btnAnterior.addEventListener("click", () => {
        if (indiceAtual > 0) {
            reproduzir(indiceAtual - 1);
        }
    });

    // Próxima música
    btnProxima.addEventListener("click", () => {
        if (indiceAtual < fila.length - 1) {
            reproduzir(indiceAtual + 1);
        }
    });

    // Próxima automaticamente ao terminar
    audio.addEventListener("ended", () => {
        if (indiceAtual < fila.length - 1) {
            reproduzir(indiceAtual + 1);
        } else {
            btnPlay.textContent = "▶";
        }
    });

    // Atualiza duração e progresso
    audio.addEventListener("loadedmetadata", () => {
        duracao.textContent = formatarTempo(audio.duration);
    });

    audio.addEventListener("timeupdate", () => {
        tempoAtual.textContent = formatarTempo(audio.currentTime);

        if (audio.duration) {
            barra.value = (audio.currentTime / audio.duration) * 100;
        }
    });

    // Permite avançar ou voltar na música
    barra.addEventListener("input", () => {
        if (audio.duration) {
            audio.currentTime = (barra.value / 100) * audio.duration;
        }
    });

    // Controle de volume
    volume.addEventListener("input", () => {
        audio.volume = Number(volume.value);
    });

    // Clique em qualquer faixa ou botão de música da página
    document.addEventListener("click", (event) => {
        const botao = event.target.closest("[data-audio-url]");
        if (!botao) return;

        const elementos = Array.from(document.querySelectorAll("[data-audio-url]"));

        fila = elementos.map(item => ({
            audio: item.dataset.audioUrl,
            titulo: item.dataset.titulo || "Música sem título",
            artista: item.dataset.artista || "Artista desconhecido",
            capa: item.dataset.capa || "/imgs/capa-padrao.png"
        }));

        const indice = elementos.indexOf(botao);

        reproduzir(indice);
    });

});