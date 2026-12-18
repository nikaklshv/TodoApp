const POMODORO_KEY = 'taskflow_pomodoro_state';
let pomodoroInterval = null;

function getPomodoroState() {
    const raw = localStorage.getItem(POMODORO_KEY);
    return raw ? JSON.parse(raw) : null;
}

function savePomodoroState(state) {
    localStorage.setItem(POMODORO_KEY, JSON.stringify(state));
}

function clearPomodoroState() {
    localStorage.removeItem(POMODORO_KEY);
    if (pomodoroInterval) {
        clearInterval(pomodoroInterval);
        pomodoroInterval = null;
    }
}

function formatTime(sec) {
    const m = String(Math.floor(sec / 60)).padStart(2, '0');
    const s = String(sec % 60).padStart(2, '0');
    return `${m}:${s}`;
}

function getRemainingSeconds(state) {
    if (!state) return 0;
    if (state.isPaused) return state.remainingSeconds;
    return Math.max(0, Math.ceil((state.endTime - Date.now()) / 1000));
}

function openTimerSetup(taskId) {
    document.querySelectorAll('[data-timer-setup]').forEach(el => el.classList.add('d-none'));
    const setup = document.querySelector(`[data-timer-setup="${taskId}"]`);
    if (setup) {
        setup.classList.remove('d-none');
        const input = setup.querySelector(`[data-timer-minutes="${taskId}"]`);
        if (input) input.focus();
    }
}

function closeTimerSetup(taskId) {
    const setup = document.querySelector(`[data-timer-setup="${taskId}"]`);
    if (setup) setup.classList.add('d-none');
}

function syncPomodoroUI() {
    const state = getPomodoroState();

    document.querySelectorAll('[data-timer-widget]').forEach(el => el.classList.add('d-none'));
    document.querySelectorAll('[data-task-card]').forEach(el => el.classList.remove('is-focusing'));
    document.querySelectorAll('[data-focus-btn]').forEach(el => el.classList.remove('d-none'));

    if (!state) return;

    closeTimerSetup(state.taskId);

    const widget = document.querySelector(`[data-timer-widget="${state.taskId}"]`);
    const card = document.querySelector(`[data-task-card="${state.taskId}"]`);
    const display = document.querySelector(`[data-timer-display="${state.taskId}"]`);
    const pauseBtn = document.querySelector(`[data-timer-pause="${state.taskId}"]`);
    const dot = document.querySelector(`[data-timer-dot="${state.taskId}"]`);
    const focusBtn = document.querySelector(`[data-focus-btn="${state.taskId}"]`);

    if (widget) widget.classList.remove('d-none');
    if (card) card.classList.add('is-focusing');
    if (focusBtn) focusBtn.classList.add('d-none');
    if (display) display.textContent = formatTime(getRemainingSeconds(state));

    if (pauseBtn) {
        pauseBtn.innerHTML = state.isPaused
            ? '<i class="bi bi-play-fill"></i>'
            : '<i class="bi bi-pause-fill"></i>';
    }

    if (dot) {
        dot.classList.toggle('paused', state.isPaused);
    }
}

async function finishPomodoro(taskId, minutes) {
    clearPomodoroState();
    syncPomodoroUI();
    await fetch(`/Todo/AddFocusTime?taskId=${taskId}&minutes=${minutes}`, { method: 'POST' });
    location.reload();
}

function ensureTicker() {
    if (pomodoroInterval) return;

    pomodoroInterval = setInterval(() => {
        const state = getPomodoroState();
        if (!state || state.isPaused) {
            clearInterval(pomodoroInterval);
            pomodoroInterval = null;
            return;
        }

        const remaining = getRemainingSeconds(state);
        const display = document.querySelector(`[data-timer-display="${state.taskId}"]`);
        if (display) display.textContent = formatTime(remaining);

        if (remaining <= 0) {
            finishPomodoro(state.taskId, state.totalMinutes);
        }
    }, 500);
}

function startPomodoro(taskId, taskTitle) {
    const input = document.querySelector(`[data-timer-minutes="${taskId}"]`);
    const minutes = Math.max(1, Math.min(240, parseInt(input?.value || '25', 10) || 25));

    const current = getPomodoroState();
    if (current && current.taskId !== taskId) {
        if (!confirm(`Таймер вже активний для завдання «${current.taskTitle}». Перемкнути на «${taskTitle}»?`)) {
            return;
        }
    }

    const totalSec = minutes * 60;
    savePomodoroState({
        taskId,
        taskTitle,
        totalMinutes: minutes,
        totalSeconds: totalSec,
        remainingSeconds: totalSec,
        endTime: Date.now() + totalSec * 1000,
        isPaused: false
    });

    closeTimerSetup(taskId);
    syncPomodoroUI();
    ensureTicker();
}

function togglePausePomodoro() {
    const state = getPomodoroState();
    if (!state) return;

    if (state.isPaused) {
        state.isPaused = false;
        state.endTime = Date.now() + state.remainingSeconds * 1000;
        savePomodoroState(state);
        syncPomodoroUI();
        ensureTicker();
    } else {
        state.remainingSeconds = getRemainingSeconds(state);
        state.isPaused = true;
        savePomodoroState(state);
        if (pomodoroInterval) {
            clearInterval(pomodoroInterval);
            pomodoroInterval = null;
        }
        syncPomodoroUI();
    }
}

function completePomodoroEarly() {
    const state = getPomodoroState();
    if (!state) return;

    const remaining = getRemainingSeconds(state);
    const totalSec = state.totalSeconds || (state.totalMinutes * 60);
    const elapsedSec = Math.max(0, totalSec - remaining);
    const elapsedMinutes = Math.max(1, Math.round(elapsedSec / 60));

    finishPomodoro(state.taskId, elapsedMinutes);
}

function cancelPomodoro() {
    clearPomodoroState();
    syncPomodoroUI();
}

document.addEventListener('DOMContentLoaded', () => {
    const state = getPomodoroState();
    if (!state) return;

    const remaining = getRemainingSeconds(state);
    if (!state.isPaused && remaining <= 0) {
        finishPomodoro(state.taskId, state.totalMinutes);
        return;
    }

    syncPomodoroUI();
    if (!state.isPaused) ensureTicker();
});