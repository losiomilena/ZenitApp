const API = "https://localhost:7149/api/habits";

async function loadDashboard() {
  const res = await fetch(`${API}/dashboard`);
  const data = await res.json();

  document.getElementById("maxStreak").innerText = data.maxStreak;
  document.getElementById("rate").innerText = data.completionRate + "%";
  document.getElementById("habits").innerText = data.totalHabits;

  document.getElementById("days").innerText =
    Object.keys(data.calendar).length;

  renderCalendar(data.calendar);
  renderChart(data);
  renderHabitProgress(data.habitProgress);
}

function renderCalendar(calendar) {
  const container = document.getElementById("calendarGrid");

  container.innerHTML = "";

  const now = new Date();
  const year = now.getFullYear();
  const month = now.getMonth();

  const firstDay = new Date(year, month, 1);
  const lastDay = new Date(year, month + 1, 0);

  const startWeekDay = firstDay.getDay();

  container.className = "calendar";

  for (let i = 0; i < startWeekDay; i++) {
    container.innerHTML += `<div class="empty"></div>`;
  }

  for (let day = 1; day <= lastDay.getDate(); day++) {
    const date = new Date(year, month, day);
    const key = date.toISOString().split("T")[0];
    const habits = calendar[key] || [];

    container.innerHTML += `
      <div class="day ${habits.length ? "active" : ""}">
        <div class="day-number">${day}</div>
        <div class="habit-tags">
          ${habits.map(h => `<span>${h}</span>`).join("")}
        </div>
      </div>
    `;
  }
}

async function loadHabits() {
  const res = await fetch(API);
  const data = await res.json();

  const container = document.getElementById("habitList");
  container.innerHTML = "";

  data.forEach(h => {
    container.innerHTML += `
      <div class="habit-item">
        <div>
          <b>${h.name}</b>
          <span>🔥 ${h.streak}</span>
        </div>
        <div>
          <button class="complete" onclick="completeHabit(${h.id})">✔</button>
          <button class="delete" onclick="deleteHabit(${h.id})">🗑</button>
        </div>
      </div>
    `;
  });
}

async function createHabit() {
  const name = document.getElementById("habitName").value;

  if (!name.trim()) return;

  await fetch(API, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ name })
  });

  document.getElementById("habitName").value = "";

  reload();
}

async function completeHabit(id) {
  await fetch(`${API}/${id}/complete`, { method: "POST" });
  reload();
}

async function deleteHabit(id) {
  await fetch(`${API}/${id}`, { method: "DELETE" });
  reload();
}

let chart;

function renderChart(data) {
  const ctx = document.getElementById("progressChart");

  const labels = [];
  const values = [];
  const today = new Date();

  for (let i = 6; i >= 0; i--) {
    const d = new Date();
    d.setDate(today.getDate() - i);

    const key = d.toISOString().split("T")[0];

    labels.push(d.getDate());
    values.push(data.calendar[key] ? data.calendar[key] : 0);
  }

  if (chart) chart.destroy();

  chart = new Chart(ctx, {
    type: "bar",
    data: {
      labels,
      datasets: [{
        label: "Hábitos completados",
        data: values,
        backgroundColor: "#00ff88"
      }]
    },
    options: {
      responsive: true,
      plugins: {
        legend: { display: false }
      },
      scales: {
        y: { beginAtZero: true }
      }
    }
  });
}

function renderHabitProgress(progress) {
  const container = document.getElementById("habitProgress");

  container.innerHTML = "";

  progress.forEach(p => {
    container.innerHTML += `
      <div class="progress-item">
        <div>${p.habit} — ${p.completionRate}%</div>
        <div class="progress-bar">
          <div class="progress-fill" style="width:${p.completionRate}%"></div>
        </div>
      </div>
    `;
  });
}

function reload() {
  loadDashboard();
  loadHabits();
}

reload();