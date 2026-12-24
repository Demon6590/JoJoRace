const App = {
    gameId: null,
    playerId: null,
    player: null,
    game: null,
    enemyId: null,
    enemy: null,
    battleLog: [],

    async startNewGame() {
        const name = document.getElementById('name').value || 'Безымянный';
        const gender = document.getElementById('gender').value;
        const birthPlace = document.getElementById('birthPlace').value || 'Неизвестно';

        try {
            const res = await API.post('/game/new', { name, gender, birthPlace });
            this.gameId = res.gameId;
            this.playerId = res.playerId;
            await this.loadState();
            UI.renderLife(this.game, this.player);
        } catch (e) {
            console.error(e);
            UI.screen.innerHTML = `<div class="card"><h3>Ошибка</h3><p>${e.message}</p></div>`;
        }
    },

    async loadState() {
        const state = await API.get(`/game/${this.gameId}/state`);
        this.game = state.game;
        this.player = state.player;
        UI.updateSidebar(this.player, this.game);
    },

    async advanceLife() {
        this.game = await API.post(`/game/${this.gameId}/life/advance`);
        await this.loadState();
        if (this.game.invited) UI.renderInvite();
        else UI.renderLife(this.game, this.player);
    },

    async startRace() {
        try {
            this.game = await API.post(`/game/${this.gameId}/race/start`);
            await this.loadState();
            await this.drawEvent();
        } catch (e) {
            console.error(e);
            UI.screen.innerHTML = `<div class="card"><h3>Ошибка</h3><p>${e.message}</p></div>`;
        }
    },

    declineRace() {
        UI.screen.innerHTML = `
      <div class="card">
        <h3>Отказ</h3>
        <p>Вы отказались от участия. Жизнь продолжается, но что-то ускользнуло...</p>
      </div>`;
    },

    async drawEvent() {
        try {
            const event = await API.get(`/game/${this.gameId}/event/random?phase=${this.game.phase}`);
            if (!event || !event.id) {
                UI.renderPhase(this.game);
                return;
            }
            UI.renderEvent(event, async (choice) => {
                const res = await API.post(`/game/${this.gameId}/event/apply`, {
                    eventId: event.id,
                    choiceId: choice.id
                });
                UI.renderOutcome({ outcomeText: res.outcomeText });
            });
        } catch (e) {
            console.error(e);
            UI.renderPhase(this.game);
        }
    },

    async continueRace() {
        this.game = await API.post(`/game/${this.gameId}/race/phase`);
        await this.loadState();

        if (this.game.pendingAttack) {
            this.enemyId = this.game.pendingAttack.attackerId;
            this.enemy = {
                name: this.game.pendingAttack.attackerName,
                stats: { health: 100, maxHealth: 100, stamina: 100, maxStamina: 100 }
            };
            this.battleLog = [];
            UI.renderBattle(this.player, this.enemy, (a, s) => this.battleRound(a, s));
            return;
        }

        if (this.game.status === 'finished') {
            UI.screen.innerHTML = `<div class="card"><h3>Гонка завершена</h3></div>`;
            return;
        }

        await this.drawEvent();
    },

    async battleRound(action, useStand) {
        const result = await API.post('/game/battle/round', {
            attackerId: this.playerId,
            defenderId: this.enemyId,
            attackerAction: action,
            useStand: !!useStand
        });

        this.battleLog.push(result.description);
        UI.renderBattleLog(this.battleLog);

        if (result.attackerStamina === 0 && result.defenderStamina === 0) {
            await API.post(`/game/${this.gameId}/battle/resolve`);
            await this.loadState();
            await this.drawEvent();
            return;
        }
        UI.screen.innerHTML = `
      <div class="card">
        <h3>Раунд</h3>
        <p>${result.description}</p>
        <p>Ваше HP: ${result.attackerHealth} | Вын.: ${result.attackerStamina}</p>
        <p>Противник HP: ${result.defenderHealth} | Вын.: ${result.defenderStamina}</p>
        <button class="choice" id="next-round">Продолжить</button>
      </div>`;
        document.getElementById('next-round').onclick = async () => {
            if (result.defenderHealth <= 0 || result.attackerHealth <= 0) {
                await API.post(`/game/${this.gameId}/battle/resolve`);
                await this.loadState();
                await this.drawEvent();
            } else {
                await this.loadState();
                UI.renderBattle(this.player, this.enemy, (a, s) => this.battleRound(a, s));
            }
        };
    },

    async processPhase() {
        this.game = await API.post(`/game/${this.gameId}/race/phase`);
        await this.loadState();

        if (this.game.pendingAttack) {
            this.enemyId = this.game.pendingAttack.attackerId;
            this.enemy = {
                name: this.game.pendingAttack.attackerName,
                stats: { health: 100, maxHealth: 100, stamina: 100, maxStamina: 100 }
            };
            this.battleLog = [];
            UI.renderBattle(this.player, this.enemy, (a, s) => this.battleRound(a, s));
            return;
        }

        if (this.game.status === 'finished') {
            UI.screen.innerHTML = `<div class="card"><h3>Гонка завершена</h3></div>`;
            return;
        }

        await this.drawEvent();
    }
};

window.addEventListener('DOMContentLoaded', () => UI.renderNewGame());