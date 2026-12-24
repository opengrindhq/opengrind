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
        const left = [...this.totals.values()];  // a copy, so the real totals stay as they are
        let topSum = 0;
        for (let pick = 0; pick < k; pick++) {
            let best = 0;
            for (let i = 1; i < left.length; i++) {
                if (left[i] > left[best]) best = i;
            }
            const picked = left[best];
            topSum += picked;
            left[best] = -1;  // used; every real total is at least 0
        }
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
