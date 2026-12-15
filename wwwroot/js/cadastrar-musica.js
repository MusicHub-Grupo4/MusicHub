 // Prévia da capa selecionada
    document.getElementById("inputCapa")?.addEventListener("change", (e) => {
        const arquivo = e.target.files?.[0];
        if (!arquivo) return;

        const preview = document.getElementById("previewCapa");
        const icone = document.getElementById("iconeCapa");
        const texto = document.getElementById("textoCapa");

        preview.src = URL.createObjectURL(arquivo);
        preview.style.display = "block";
        icone.style.display = "none";
        texto.textContent = arquivo.name;
    });

    // Calcula automaticamente os segundos quando o arquivo de áudio é escolhido
    function calcularDuracao(inputAudio) {
        const arquivo = inputAudio.files?.[0];
        if (!arquivo) return;

        const faixa = inputAudio.closest(".faixa");
        const inputDuracao = faixa.querySelector('input[name*=".DuracaoSegundos"]');

        const audioTemp = document.createElement("audio");
        const urlTemp = URL.createObjectURL(arquivo);
        audioTemp.src = urlTemp;

        audioTemp.addEventListener("loadedmetadata", () => {
            if (Number.isFinite(audioTemp.duration) && audioTemp.duration > 0) {
                inputDuracao.value = Math.round(audioTemp.duration);
            }
            URL.revokeObjectURL(urlTemp);
        });
    }

    function reindexarFaixas() {
        const faixas = document.querySelectorAll("#lista-faixas .faixa");
        faixas.forEach((faixa, index) => {
            faixa.querySelector("h4").textContent = `Faixa ${index + 1}:`;
            faixa.querySelector('input[name*=".Nome"]').name = `Faixas[${index}].Nome`;
            faixa.querySelector('select[name*=".IdGenero"]').name = `Faixas[${index}].IdGenero`;
            faixa.querySelector('input[name*=".Audio"]').name = `Faixas[${index}].Audio`;
            faixa.querySelector('input[name*=".DuracaoSegundos"]').name = `Faixas[${index}].DuracaoSegundos`;
        });
    }

    function adicionarFaixa() {
        const lista = document.getElementById("lista-faixas");
        const opcoesGeneros = document.getElementById("opcoes-generos").innerHTML;
        const index = document.querySelectorAll("#lista-faixas .faixa").length;

        const faixa = document.createElement("div");
        faixa.className = "faixa";

        faixa.innerHTML = `
            <div class="faixa-topo">
                <h4>Faixa ${index + 1}:</h4>
                <button type="button" class="btn-remover-faixa" onclick="removerFaixa(this)">Remover</button>
            </div>

            <div class="campo campo-nome-faixa">
                <label>Nome:</label>
                <small>(Campo obrigatório para álbum)</small>
                <input type="text"
                       name="Faixas[${index}].Nome"
                       placeholder="Nome da música"
                       required>
            </div>

            <div class="campo">
                <label>Gênero:</label>
                <small>(Campo obrigatório)</small>
                <select name="Faixas[${index}].IdGenero" required>
                    ${opcoesGeneros}
                </select>
            </div>

            <div class="campo">
                <label>Áudio:</label>
                <small>(Campo obrigatório — a duração será calculada automaticamente)</small>
                <input type="file"
                       name="Faixas[${index}].Audio"
                       accept="audio/*"
                       onchange="calcularDuracao(this)"
                       required>
            </div>

            <div class="campo">
                <label>Duração (em segundos):</label>
                <small>(Campo obrigatório)</small>
                <input type="number"
                       name="Faixas[${index}].DuracaoSegundos"
                       min="1"
                       placeholder="Ex.: 210"
                       required>
            </div>
        `;

        lista.appendChild(faixa);
    }

    function removerFaixa(botao) {
        botao.closest(".faixa").remove();
        reindexarFaixas();
    }

    function atualizarTipo() {
        const tipo = document.querySelector('input[name="TipoAlbum"]:checked')?.value;
        const botao = document.getElementById("botao-adicionar");
        const faixas = document.querySelectorAll(".faixa");

        const single = tipo === "Single";

        botao.style.display = single ? "none" : "inline-block";

        if (single) {
            faixas.forEach((faixa, indice) => {
                if (indice > 0) {
                    faixa.remove();
                }
            });
            reindexarFaixas();
        }

        document.querySelectorAll(".campo-nome-faixa").forEach(campo => {
            campo.style.display = single ? "none" : "block";
            campo.querySelector("input").required = !single;
        });
    }

    document.querySelectorAll('input[name="TipoAlbum"]').forEach(radio => {
        radio.addEventListener("change", atualizarTipo);
    });

    atualizarTipo();