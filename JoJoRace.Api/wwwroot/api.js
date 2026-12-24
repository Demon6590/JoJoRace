const API = {
    base: '/api',

    async post(path, body) {
        const res = await fetch(this.base + path, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(body ?? {})
        });
        if (!res.ok) throw new Error(`Ошибка ${res.status}`);
        return res.json();
    },

    async get(path) {
        const res = await fetch(this.base + path);
        if (!res.ok) throw new Error(`Ошибка ${res.status}`);
        return res.json();
    }
};