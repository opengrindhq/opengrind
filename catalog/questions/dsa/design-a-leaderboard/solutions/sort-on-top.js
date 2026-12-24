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
        const before = this.totals.get(playerId) || 0;
        this.totals.set(playerId, before + score);
    }

    /**
     * @param {number} k
     * @return {number}
     */
    top(k) {
        const ranked = [...this.totals.values()].sort((a, b) => b - a);
        let topSum = 0;
        for (let i = 0; i < k; i++) topSum += ranked[i];
        return topSum;
    }

    /**
     * @param {number} playerId
     * @return {void}
     */
    reset(playerId) {
        this.totals.set(playerId, 0);
    }
}
