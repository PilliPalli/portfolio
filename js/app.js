
async function downloadCv(url, fileName) {
    try {
        const resolvedUrl = new URL(url, document.baseURI).href;

        const response = await fetch(resolvedUrl, { cache: 'no-store' });
        if (!response.ok) throw new Error(`Fehler beim Abrufen der Datei: ${response.status}`);

        const blob = await response.blob();
        const objectUrl = window.URL.createObjectURL(blob);

        const a = document.createElement("a");
        a.href = objectUrl;
        a.download = fileName || url.substring(url.lastIndexOf("/") + 1);
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        window.URL.revokeObjectURL(objectUrl);
    } catch (error) {
        console.error("CV-Download fehlgeschlagen:", error);
        // Fallback: im Tab öffnen (z. B. für iOS Safari)
        try { window.open(url, "_blank"); } catch {}
    }
}
window.downloadCv = downloadCv;


window.initTerminal = function () {
    window.terminalReady = true;
    console.log('Terminal initialized');
};

window.bindTerminalInput = function () {
    const input = document.querySelector('.terminal-input input');
    if (!input) return;

    if (input._terminalBound) return;
    input._terminalBound = true;

    input.addEventListener('keydown', (e) => {
        if (e.key === 'Tab') {
            e.preventDefault();
        }
    });

    input.addEventListener('keyup', (e) => {
        if (e.key === 'Tab') {
            setTimeout(() => input.focus(), 0);
        }
    });
};

window.setDocumentLanguage = language => { document.documentElement.lang = language; };

// Text animation
window.animateText = function(text, elementId, speed = 50) {
    return new Promise(resolve => {
        const element = document.getElementById(elementId);
        if (!element) {
            resolve();
            return;
        }

        element.textContent = '';
        let i = 0;

        const interval = setInterval(() => {
            if (i < text.length) {
                element.textContent += text.charAt(i);
                i++;
            } else {
                clearInterval(interval);
                resolve();
            }
        }, speed);
    });
};

window.scrollTerminalToBottom = function () {
    const el = document.getElementById('terminal-body');
    if (el) {
        el.scrollTop = el.scrollHeight;
    }
};

window.portfolioChat = {
    detach() {},
    attach(panel) {
        const mobile = matchMedia('(max-width: 768px), (pointer: coarse)');
        const viewport = window.visualViewport;
        const update = () => {
            panel.style.setProperty('--chat-top', (viewport?.offsetTop ?? 0) + 'px');
            panel.style.setProperty('--chat-height', (viewport?.height ?? innerHeight) + 'px');
        };
        const layout = () => {
            panel.close();
            document.documentElement.classList.toggle('chat-locked', mobile.matches);
            if (mobile.matches) panel.showModal();
            else panel.show();
            update();
        };
        const events = new AbortController();
        const options = { signal: events.signal };
        panel.addEventListener('cancel', event => {
            event.preventDefault();
            panel.querySelector('.chat-icon').click();
        }, options);
        mobile.addEventListener('change', layout, options);
        viewport?.addEventListener('resize', update, options);
        viewport?.addEventListener('scroll', update, options);
        window.addEventListener('resize', update, options);
        layout();
        window.portfolioChat.detach = () => {
            events.abort();
            panel.close();
            document.documentElement.classList.remove('chat-locked');
        };
        return mobile.matches;
    },
    scrollToBottom: function () {
        const messages = document.getElementById('portfolio-chat-messages');
        if (messages) messages.scrollTop = messages.scrollHeight;
    }
};