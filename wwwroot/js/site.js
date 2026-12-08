document.addEventListener('DOMContentLoaded', () => {
    const fab = document.getElementById('aiFabBtn');
    const panel = document.getElementById('aiMiniPanel');
    const closeBtn = document.getElementById('aiMiniClose');
    const input = document.getElementById('aiMiniInput');
    const sendBtn = document.getElementById('aiMiniSend');
    const msgs = document.getElementById('aiMiniMessages');
    const token = document.querySelector('#globalTokenForm input[name="__RequestVerificationToken"]')?.value;
    if (!fab || !panel) return;
    fab.addEventListener('click', () => panel.classList.toggle('d-none'));
    closeBtn?.addEventListener('click', () => panel.classList.add('d-none'));
    const esc = value => String(value ?? '').replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
    const fmt = value => esc(value).replace(/\*\*(.*?)\*\*/g, '<strong>$1</strong>').replace(/\n/g, '<br>');
    async function sendMini() {
        const q = input.value.trim();
        if (!q || sendBtn.disabled) return;
        msgs.insertAdjacentHTML('beforeend', `<div class="ai-bubble user ms-auto">${esc(q)}</div>`);
        input.value = ''; sendBtn.disabled = true;
        const loading = document.createElement('div'); loading.className = 'ai-bubble bot text-muted'; loading.textContent = 'Searching records...'; msgs.appendChild(loading);
        msgs.scrollTop = msgs.scrollHeight;
        try {
            const res = await fetch('/AiAgent/Ask', { method:'POST', headers:{'Content-Type':'application/json','RequestVerificationToken':token || ''}, body:JSON.stringify({query:q}) });
            const data = await res.json(); loading.remove();
            const reply = document.createElement('div'); reply.className = 'ai-bubble bot'; reply.innerHTML = fmt(res.ok ? (data.answer || 'No matching information was found.') : (data.error || 'Unable to process this question.'));
            msgs.appendChild(reply);
        } catch { loading.remove(); const err=document.createElement('div'); err.className='ai-bubble bot text-danger'; err.textContent='The AI service is temporarily unavailable. Please try again.'; msgs.appendChild(err); }
        finally { sendBtn.disabled=false; msgs.scrollTop=msgs.scrollHeight; }
    }
    sendBtn?.addEventListener('click', sendMini);
    input?.addEventListener('keydown', e => { if (e.key === 'Enter') sendMini(); });
});
