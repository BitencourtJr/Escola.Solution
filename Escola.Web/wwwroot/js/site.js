// site.js - helpers simples para UI
window.escola = window.escola || {};

(function (escola) {
    // Exibe uma mensagem temporária no topo do container (ou em elemento alvo)
    escola.showMessage = function (message, type = 'success', duration = 5000, targetSelector) {
        var target = document.querySelector(targetSelector || '.container') || document.body;
        var msg = document.createElement('div');
        msg.className = 'operation-message ' + (type === 'success' ? 'success' : 'error');
        msg.textContent = message;
        // posiciona no topo do target
        target.insertBefore(msg, target.firstChild);
        setTimeout(function () {
            msg.style.transition = 'opacity 0.4s ease';
            msg.style.opacity = '0';
            setTimeout(function () { msg.remove(); }, 400);
        }, duration);
    };

    // Formata decimal para moeda pt-BR (R$ 0,00)
    escola.formatCurrency = function (value) {
        try {
            return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(value);
        } catch (e) {
            return value;
        }
    };

    // Formata data para dd/mm/yyyy (recebe Date ou timestamp)
    escola.formatDate = function (d) {
        var date = (d instanceof Date) ? d : new Date(d);
        var day = String(date.getDate()).padStart(2, '0');
        var month = String(date.getMonth() + 1).padStart(2, '0');
        var year = date.getFullYear();
        return day + '/' + month + '/' + year;
    };

    // Proteção simples para evitar múltiplos cliques
    escola.disableButton = function (btn) {
        if (!btn) return;
        btn.disabled = true;
        btn.dataset._prevText = btn.innerHTML;
        btn.innerHTML = 'Aguarde...';
    };

    escola.enableButton = function (btn) {
        if (!btn) return;
        btn.disabled = false;
        if (btn.dataset._prevText) {
            btn.innerHTML = btn.dataset._prevText;
            delete btn.dataset._prevText;
        }
    };

    // Exportar para window
    window.escola = escola;
})(window.escola);