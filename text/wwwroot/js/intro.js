
function togglePassword(inputId, el) {
    const input = document.getElementById(inputId);

    if (!input) return;

    if (input.type === "password") {
        input.type = "text";
        el.innerHTML = `<svg width="22" height="22" viewBox="0 0 24 24" fill="none"
            stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path>
            <circle cx="12" cy="12" r="3"></circle>
        </svg>`;
    } else {
        input.type = "password";
        el.innerHTML = `<svg width="22" height="22" viewBox="0 0 24 24" fill="none"
            stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19m-6.72-1.07a3 3 0 1 1-4.24-4.24"></path>
            <line x1="1" y1="1" x2="23" y2="23"></line>
        </svg>`;
    }
}

function validatePassword() {
    const password = document.getElementById("regPassword").value;
    const confirmPassword = document.getElementById("confirmPassword").value;

    if (password !== confirmPassword) {
        alert("Mật khẩu nhập lại không khớp. Vui lòng kiểm tra lại!");
        return false;   // 🔴 CHẶN SUBMIT
    }

    return true;        // 🟢 CHO SUBMIT
}
// ── CHATBOT ──
let chatOpen = false;
let messages = [];
let isTyping = false;

// Gemini API key (replace with real key for production)
const GEMINI_API_KEY = 'AIzaSyCn_nMZ64oVfIL2ASn0QG8Hb1JG71gMfnA';
const GEMINI_URL = `https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key=${GEMINI_API_KEY}`;
const SYSTEM_PROMPT = `Bạn là Ferrari AI Assistant — chuyên gia tư vấn siêu xe Ferrari cao cấp của Ferrari Vietnam.

Website Ferrari Vietnam cung cấp các dòng xe sau (2024):
- SF90 Stradale: $507,000 — Hypercar Hybrid 986HP, 0-100km/h 2.5s
- 812 Superfast: $340,000 — V12 NA 789HP, 0-100km/h 2.9s  
- 296 GTB: $323,000 — V6 Hybrid 819HP, 0-100km/h 2.9s
- F8 Tributo: $276,000 — V8 Turbo 710HP, 0-100km/h 2.9s
- Portofino M: $235,000 — V8 Convertible 620HP, 0-100km/h 3.3s
- Roma: $222,000 — V8 Grand Tourer 612HP, 0-100km/h 3.4s

Dịch vụ: Đặt lịch lái thử, tư vấn cấu hình, bảo dưỡng, phụ tùng chính hãng.
Showroom: TP.HCM và Hà Nội.

Nguyên tắc trả lời:
- Trả lời tiếng Việt, ngắn gọn 2-3 câu (trừ khi cần so sánh chi tiết)
- Phong cách: chuyên nghiệp, sang trọng, nhiệt tình
- Dùng emoji phù hợp
- Luôn gợi ý bước tiếp theo (lái thử, liên hệ showroom...)`;

function toggleChat() {
    chatOpen = !chatOpen;
    const btn = document.getElementById('chatBubbleBtn');
    const box = document.getElementById('chatbox');
    btn.classList.toggle('open', chatOpen);
    box.classList.toggle('open', chatOpen);
    // Remove notification dot
    const notif = btn.querySelector('.chat-notif');
    if (notif) notif.style.display = 'none';
    if (chatOpen) document.getElementById('cb-input').focus();
}

function getTime() {
    return new Date().toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' });
}

function appendMsg(text, role) {
    const body = document.getElementById('cb-body');
    const row = document.createElement('div');
    row.className = 'cb-msg-row' + (role === 'user' ? ' user' : '');

    const av = document.createElement('div');
    av.className = 'cb-msg-av ' + role;
    av.textContent = role === 'ai' ? '🐎' : '👤';

    const bubble = document.createElement('div');
    bubble.className = 'cb-bubble ' + role;
    bubble.innerHTML = text.replace(/\n/g, '<br>');

    if (role === 'user') { row.appendChild(bubble); row.appendChild(av); }
    else { row.appendChild(av); row.appendChild(bubble); }

    body.appendChild(row);
    body.scrollTop = body.scrollHeight;
}

function showTypingIndicator() {
    const body = document.getElementById('cb-body');
    const row = document.createElement('div');
    row.className = 'cb-msg-row'; row.id = 'typing-row';

    const av = document.createElement('div');
    av.className = 'cb-msg-av ai'; av.textContent = '🐎';

    const bubble = document.createElement('div');
    bubble.className = 'cb-bubble ai typing-dots';
    bubble.innerHTML = '<div class="dot"></div><div class="dot"></div><div class="dot"></div>';

    row.appendChild(av); row.appendChild(bubble);
    body.appendChild(row);
    body.scrollTop = body.scrollHeight;
}

function removeTyping() {
    const t = document.getElementById('typing-row');
    if (t) t.remove();
}

async function callGemini(userText) {
    const geminiMessages = messages.map(m => ({
        role: m.role === 'assistant' ? 'model' : 'user',
        parts: [{ text: m.content }]
    }));

    const body = {
        // TRẢ LẠI ĐÚNG CHUẨN CỦA GOOGLE REST API
        system_instruction: { parts: [{ text: SYSTEM_PROMPT }] },
        contents: geminiMessages,
        generationConfig: { maxOutputTokens: 512, temperature: 0.8 }
    };

    const res = await fetch(GEMINI_URL, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(body)
    });

    if (!res.ok) {
        const err = await res.json();
        console.error("Chi tiết lỗi API:", err);
        // Bắt chính xác câu thông báo lỗi từ hệ thống Google
        throw new Error(err.error?.message || `HTTP Error: ${res.status}`);
    }

    const data = await res.json();
    return data.candidates?.[0]?.content?.parts?.[0]?.text || 'Xin lỗi, không có dữ liệu trả về.';
}

async function sendMessage() {
    const input = document.getElementById('cb-input');
    const sendBtn = document.getElementById('cb-send');
    const text = input.value.trim();
    if (!text || isTyping) return;

    input.value = '';
    input.style.height = 'auto';
    appendMsg(text, 'user');
    messages.push({ role: 'user', content: text });

    isTyping = true;
    sendBtn.disabled = true;
    showTypingIndicator();

    try {
        const reply = await callGemini(text);
        removeTyping();
        appendMsg(reply, 'ai');
        messages.push({ role: 'assistant', content: reply });
    } catch (err) {
        removeTyping();
        // THAY ĐỔI QUAN TRỌNG: Tạm thời tắt getLocalReply để in thẳng lỗi thật ra màn hình
        const realError = "🚨 Lỗi hệ thống: " + err.message;
        appendMsg(realError, 'ai');
        // Không lưu câu báo lỗi này vào lịch sử hội thoại để tránh làm hỏng luồng chat
    }

    isTyping = false;
    sendBtn.disabled = false;
    input.focus();
}
function getLocalReply(msg) {
    const m = msg.toLowerCase();
    if (m.includes('giá') || m.includes('bao nhiêu') || m.includes('ngân sách'))
        return 'Bộ sưu tập Ferrari Vietnam 2024 có giá từ $222,000 (Roma) đến $507,000 (SF90 Stradale) 💰. Bạn đang nhắm đến mức ngân sách nào để tôi tư vấn chính xác hơn?';
    if (m.includes('sf90') || m.includes('hypercar'))
        return 'Ferrari SF90 Stradale là đỉnh cao công nghệ với hệ dẫn động hybrid 986HP, tăng tốc 0-100km/h chỉ 2.5 giây ⚡. Giá từ $507,000. Đây là chiếc Ferrari nhanh nhất từng được sản xuất cho đường phố!';
    if (m.includes('lái thử') || m.includes('test drive') || m.includes('đặt lịch'))
        return 'Tuyệt vời! Tôi sẽ kết nối bạn với showroom Ferrari gần nhất 📅. Vui lòng cho biết bạn ở TP.HCM hay Hà Nội, và mẫu xe bạn muốn trải nghiệm?';
    if (m.includes('so sánh') || m.includes('compare'))
        return 'Tôi sẵn sàng so sánh chi tiết các dòng xe cho bạn! ⚖️ Bạn muốn so sánh cụ thể những mẫu xe nào?';
    if (m.includes('nhanh nhất') || m.includes('mạnh nhất'))
        return 'Ferrari SF90 Stradale là vua tốc độ với 986HP và 0-100km/h trong 2.5 giây 🏆. Tiếp theo là 812 Superfast với 789HP động cơ V12 hút khí tự nhiên — âm thanh thuần khiết không AI nào sánh được!';
    if (m.includes('showroom') || m.includes('địa chỉ') || m.includes('ở đâu'))
        return 'Ferrari Vietnam có showroom tại 🏢 TP.HCM (Quận 1) và Hà Nội (Tây Hồ). Bạn muốn tôi cung cấp địa chỉ chi tiết và giờ mở cửa không?';
    return 'Cảm ơn bạn đã liên hệ Ferrari Vietnam! 🐎 Tôi đang kết nối với hệ thống AI để trả lời chính xác nhất. Trong lúc chờ, bạn có thể hỏi về giá xe, thông số kỹ thuật, hoặc đặt lịch lái thử!';
}

function sendQuick(text) {
    document.getElementById('cb-input').value = text;
    sendMessage();
}

document.addEventListener("DOMContentLoaded", function () {
    // Auto-resize textarea
    const cbInput = document.getElementById('cb-input');
    if (cbInput) {
        cbInput.addEventListener('input', function () {
            this.style.height = 'auto';
            this.style.height = Math.min(this.scrollHeight, 90) + 'px';
        });

        // Enter to send
        cbInput.addEventListener('keydown', e => {
            if (e.key === 'Enter' && !e.shiftKey) { e.preventDefault(); sendMessage(); }
        });
    }
});