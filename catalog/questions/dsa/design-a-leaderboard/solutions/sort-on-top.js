class Leaderboard {
    constructor() {
        this.totals = new Map();  // player id -> total score
    }

    /**
     * @param {number} playerId
     * @param {number} score
     * @return {void}
     */
    addScore(playerId, score) {
        this.totals.set(playerId, (this.totals.get(playerId) || 0) + score);
    }

    /**
     * @param {number} k
     * @return {number}
     */
    top(k) {
        const all = [...this.totals.values()].sort((a, b) => b - a);
        let sum = 0;
        for (let i = 0; i < k; i++) sum += all[i];
        return sum;
    }

    /**
     * @param {number} playerId
     * @return {void}
     */
    reset(playerId) {
        this.totals.set(playerId, 0);
    }
}
