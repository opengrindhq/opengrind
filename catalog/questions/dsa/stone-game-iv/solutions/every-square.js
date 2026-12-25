/**
 * @param {number} n
 * @return {boolean}
 */
function winnerSquareGame(n) {
    const wins = new Array(n + 1).fill(false);
    for (let i = 1; i <= n; i++) {
        // Tries every number of stones from 1 to i, and keeps the ones that are perfect squares.
        let win = false;
        for (let k = 1; k <= i; k++) {
            const root = Math.floor(Math.sqrt(k));
            if (root * root === k) {
                const left = i - k;
                if (!wins[left]) {
                    win = true;
                }
            }
        }
        wins[i] = win;
    }
    return wins[n];
}
