/**
 * @param {number} n
 * @return {boolean}
 */
function winnerSquareGame(n) {
    const wins = new Array(n + 1).fill(false);
    for (let i = 1; i <= n; i++) {
        let win = false;
        for (let s = 1; s * s <= i; s++) {
            const sq = s * s;
            const left = i - sq;
            if (!wins[left]) {
                win = true;
                break;
            }
        }
        wins[i] = win;
    }
    return wins[n];
}
