/**
 * @param {number} n
 * @return {boolean}
 */
function winnerSquareGame(n) {
    const wins = new Array(n + 1).fill(false);
    for (let i = 1; i <= n; i++) {
        for (let s = 1; s * s <= i; s++) {
            if (!wins[i - s * s]) {
                wins[i] = true;
                break;
            }
        }
    }
    return wins[n];
}
