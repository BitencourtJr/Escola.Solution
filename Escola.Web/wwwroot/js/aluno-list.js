// aluno-list.js - handlers para lista de alunos (exclusão e import)
// Proteções: evita registro duplo de handlers e evita múltiplos envios de import

if (!window.escola) window.escola = {};
if (!window.escola._alunoListInit) {
    (function () {
        window.escola._alunoListInit = true;
        window.escola._isImporting = false;

        // Delegation para o botão excluir (evita múltiplos handlers por botão)
        const table = document.getElementById('alunos-table');
        if (table) {
            table.addEventListener('click', async function (ev) {
                const btn = ev.target.closest('.btn-delete');
                if (!btn) return;
                ev.preventDefault();

                const id = btn.getAttribute('data-id');
                if (!id) return;
                if (!confirm('Excluir este aluno?')) return;

                btn.disabled = true;
                try {
                    const resp = await fetch(window.escola.routes.deleteUrl, {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                        body: `id=${encodeURIComponent(id)}`
                    });
                    const json = await resp.json();
                    if (json.success) {
                        const row = document.querySelector(`tr[data-aluno-id="${id}"]`);
                        if (row) row.remove();
                        window.escola.showMessage('Aluno removido com sucesso.', 'success');
                    } else {
                        alert('Erro: ' + (json.error || 'Erro ao excluir.'));
                    }
                } catch (err) {
                    console.error(err);
                    alert('Erro de rede ao excluir.');
                } finally {
                    btn.disabled = false;
                }
            });
        }

        // Import
        const importBtn = document.getElementById('btn-import');
        if (importBtn) {
            importBtn.addEventListener('click', async function (e) {
                e.preventDefault();
                if (window.escola._isImporting) return; // já em andamento
                const fileInput = document.getElementById('import-file');
                const msg = document.getElementById('import-message');
                if (!fileInput || !fileInput.files.length) {
                    if (msg) { msg.style.color = 'red'; msg.textContent = 'Selecione um arquivo.'; }
                    return;
                }

                window.escola._isImporting = true;
                importBtn.disabled = true;
                const originalText = importBtn.innerText;
                importBtn.innerText = 'Importando...';

                try {
                    const formData = new FormData();
                    formData.append('file', fileInput.files[0]);

                    const resp = await fetch(window.escola.routes.importUrl, {
                        method: 'POST',
                        body: formData
                    });
                    const json = await resp.json();
                    if (json.success) {
                        if (msg) { msg.style.color = 'green'; msg.textContent = 'Importação realizada com sucesso.'; }
                        window.escola.showMessage('Importação realizada com sucesso. Atualize a página para ver os novos alunos.', 'success');
                    } else {
                        if (msg) { msg.style.color = 'red'; msg.textContent = json.error || 'Erro na importação.'; }
                        window.escola.showMessage(json.error || 'Erro na importação.', 'error');
                    }
                } catch (err) {
                    console.error(err);
                    if (msg) { msg.style.color = 'red'; msg.textContent = 'Erro de rede na importação.'; }
                } finally {
                    window.escola._isImporting = false;
                    importBtn.disabled = false;
                    importBtn.innerText = originalText;
                }
            });
        }
    })();
}