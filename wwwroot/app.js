document.addEventListener("DOMContentLoaded", () => {
    fetchPlays();
    fetchTickets();
});

document.getElementById('addPlayForm').addEventListener('submit', function(e) {
    e.preventDefault();
    addPlay();
});

function showAlert(message, isError = false) {
    const alertBox = document.getElementById('alertBox');
    alertBox.className = `alert ${isError ? 'alert-danger' : 'alert-success'} mt-3 border border-dark`;
    alertBox.textContent = message;
    alertBox.classList.remove('d-none');
    setTimeout(() => alertBox.classList.add('d-none'), 5000);
}

async function fetchPlays() {
    try {
        const response = await fetch('/api/plays');
        const plays = await response.json();
        const tbody = document.getElementById('playsTableBody');
        tbody.innerHTML = '';

        plays.forEach(play => {
            const date = new Date(play.date).toLocaleString('uk-UA');
            tbody.innerHTML += `
                <tr>
                    <td>${play.id}</td>
                    <td><strong>${play.title}</strong></td>
                    <td>${play.author}</td>
                    <td>${date}</td>
                    <td><span class="badge ${play.availableSeats > 0 ? 'bg-dark' : 'bg-danger'}">${play.availableSeats}</span></td>
                    <td>${play.price} грн</td>
                    <td>
                        <button class="btn btn-sm btn-dark" onclick="buyTicket(${play.id})" ${play.availableSeats === 0 ? 'disabled' : ''}>Купити</button>
                        <button class="btn btn-sm btn-outline-dark" onclick="deletePlay(${play.id})">Видалити</button>
                    </td>
                </tr>
            `;
        });
    } catch (error) { showAlert('Помилка завантаження афіші', true); }
}

async function fetchTickets() {
    try {
        const response = await fetch('/api/tickets');
        const tickets = await response.json();
        const tbody = document.getElementById('ticketsTableBody');
        tbody.innerHTML = '';

        tickets.forEach(ticket => {
            const statusBadge = ticket.isReturned 
                ? '<span class="badge bg-secondary">Повернуто</span>' 
                : '<span class="badge bg-success">Дійсний</span>';
            
            tbody.innerHTML += `
                <tr class="${ticket.isReturned ? 'table-secondary' : ''}">
                    <td><strong>№ ${ticket.id}</strong></td>
                    <td>${ticket.playTitle}</td>
                    <td>${ticket.pricePaid} грн</td>
                    <td>${statusBadge}</td>
                </tr>
            `;
        });
    } catch (error) { console.error('Помилка завантаження квитків'); }
}

async function buyTicket(playId) {
    try {
        const response = await fetch(`/api/tickets/buy/${playId}`, { method: 'POST' });
        const data = await response.json();
        
        if (response.ok) {
            showAlert(`Успіх! Ваш квиток №${data.id} на '${data.playTitle}' придбано.`);
            fetchPlays();
            fetchTickets();
        } else {
            showAlert(`Помилка: ${data.error}`, true);
        }
    } catch (error) { showAlert('Сталася помилка при купівлі', true); }
}

async function returnTicket() {
    const ticketId = document.getElementById('ticketId').value;
    if (!ticketId) return showAlert('Введіть ID квитка', true);

    try {
        const response = await fetch(`/api/tickets/return/${ticketId}`, { method: 'PUT' });
        const data = await response.json();
        
        if (response.ok) {
            showAlert(`Квиток повернуто. До виплати (штраф 20%): ${data.refundAmount} грн.`);
            fetchPlays();
            fetchTickets();
            document.getElementById('ticketId').value = '';
        } else {
            showAlert(`Помилка: ${data.error}`, true);
        }
    } catch (error) { showAlert('Сталася помилка при поверненні', true); }
}

async function addPlay() {
    const newPlay = {
        title: document.getElementById('pTitle').value,
        author: document.getElementById('pAuthor').value,
        genre: document.getElementById('pGenre').value,
        date: document.getElementById('pDate').value,
        seats: parseInt(document.getElementById('pSeats').value),
        price: parseFloat(document.getElementById('pPrice').value)
    };

    try {
        const response = await fetch('/api/plays', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(newPlay)
        });
        const data = await response.json();

        if (response.ok) {
            showAlert('Виставу успішно додано в афішу!');
            document.getElementById('addPlayForm').reset();
            fetchPlays();
        } else {
            showAlert(`Помилка: ${data.error}`, true);
        }
    } catch (error) { showAlert('Помилка при додаванні вистави', true); }
}

async function deletePlay(playId) {
    if (!confirm('Ви впевнені, що хочете видалити цю виставу?')) return;

    try {
        const response = await fetch(`/api/plays/${playId}`, { method: 'DELETE' });
        
        if (response.ok) {
            showAlert('Виставу видалено.');
            fetchPlays();
        } else {
            const data = await response.json();
            showAlert(`Помилка: ${data.error}`, true);
        }
    } catch (error) { showAlert('Сталася помилка при видаленні', true); }
}