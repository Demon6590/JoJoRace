const UI = {
    screen: document.getElementById('screen'),

    renderNewGame() {
        this.screen.innerHTML = `
      <div class="card">
        <h3>Создание персонажа</h3>
        <input id="name" placeholder="Имя" />
        <select id="gender">
          <option value="male">Мужской</option>
          <option value="female">Женский</option>
        </select>
        <input id="birthPlace" placeholder="Место рождения" />
        <button class="choice" id="start-btn">Начать жизнь</button>
      </div>`;
        document.getElementById('start-btn').onclick = () => App.startNewGame();
    },

    renderLife(game, player) {
        const stageName = {
            childhood: 'Детство',
            child: 'Ребёнок',
            teenager: 'Подросток',
            adult: 'Взрослый'
        }[player.stage] || '—';

        this.screen.innerHTML = `
      <div class="card">
        <h3>Возраст: ${player.age} лет</h3>
        <p class="stage">Этап: ${stageName}</p>
        <p>${player.name}, ${player.motivation}. Вы живёте обычной жизнью.</p>
        <button class="choice" id="advance-btn">Прожить год</button>
      </div>`;
        document.getElementById('advance-btn').onclick = () => App.advanceLife();
    },

    renderInvite() {
        this.screen.innerHTML = `
      <div class="card">
        <h3>Приглашение</h3>
        <p>Вам пришло приглашение на «Гонку за желанием». Принять?</p>
        <button class="choice" id="accept-btn">Принять</button>
        <button class="choice" id="decline-btn">Отказаться</button>
      </div>`;
        document.getElementById('accept-btn').onclick = () => App.startRace();
        document.getElementById('decline-btn').onclick = () => App.declineRace();
    },

    renderEvent(event, onChoice) {
        const choicesHtml = event.choices.map(c =>
            `<button class="choice" data-id="${c.id}">${c.text}</button>`).join('');

        this.screen.innerHTML = `
      <div class="card">
        <h3>Событие</h3>
        <p>${event.description}</p>
        ${choicesHtml}
      </div>`;

        this.screen.querySelectorAll('button.choice').forEach(btn => {
            btn.onclick = () => {
                const choice = event.choices.find(c => c.id == btn.dataset.id);
                onChoice(choice);
            };
        });
    },

    renderOutcome(choice) {
        this.screen.innerHTML = `
      <div class="card">
        <h3>Результат</h3>
        <p>${choice.outcomeText}</p>
        <button class="choice" id="continue-btn">Продолжить</button>
      </div>`;
        document.getElementById('continue-btn').onclick = () => App.continueRace();
    },

    renderPhase(game) {
        this.screen.innerHTML = `
      <div class="card">
        <h3>День ${game.day}, фаза: ${translatePhase(game.phase)}</h3>
        <p>Гонка продолжается. Время идёт.</p>
        <button class="choice" id="phase-btn">Продолжить</button>
      </div>`;
        document.getElementById('phase-btn').onclick = () => App.processPhase();
    },

    renderBattle(player, enemy, onAction) {
        const hp = (c) => `${c.stats.health}/${c.stats.maxHealth}`;
        const st = (c) => `${c.stats.stamina}/${c.stats.maxStamina}`;

        this.screen.innerHTML = `
      <div class="card">
        <h3>Бой: ${player.name} против ${enemy.name}</h3>
        <p>Ваше HP: ${hp(player)} | Выносливость: ${st(player)}</p>
        <p>Противник: ${enemy.name} | HP: ${hp(enemy)} | Выносливость: ${st(enemy)}</p>
        <button class="choice" data-act="0">Атака (10 вын.)</button>
        <button class="choice" data-act="1">Блок (5 вын.)</button>
        <button class="choice" data-act="2">Контратака (15 вын.)</button>
      </div>`;

        this.screen.querySelectorAll('button.choice').forEach(btn => {
            btn.onclick = () => onAction(parseInt(btn.dataset.act), false);
        });
    },

    renderBattleLog(lines) {
        const log = document.getElementById('battle-log');
        if (!log) return;
        log.innerHTML = lines.map(l => `<div class="log-line">${l}</div>`).join('');
        log.scrollTop = log.scrollHeight;
    },
    updateSidebar(player, game) {
        document.getElementById('char-name').textContent = player.name;
        document.getElementById('char-age').textContent = player.age ?? '—';
        document.getElementById('char-race').textContent = player.race === 0 ? 'Человек' : 'Вампир';
        document.getElementById('char-stand').textContent = player.standName || '—';
        document.getElementById('race-day').textContent = game.day ?? '—';
        document.getElementById('race-phase').textContent = translatePhase(game.phase);

        document.getElementById('hp-bar').style.width =
            (player.stats.health / player.stats.maxHealth * 100) + '%';
        document.getElementById('st-bar').style.width =
            (player.stats.stamina / player.stats.maxStamina * 100) + '%';
    }
};

function translatePhase(p) {
    return { dawn: 'Рассвет', day: 'День', night: 'Ночь', life: 'Жизнь' }[p] || p;
}