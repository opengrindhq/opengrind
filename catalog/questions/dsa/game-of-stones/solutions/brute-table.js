/**
 * @param {number[]} stones
 * @return {string[]}
 */
function gameOfStones(stones) {
    const answers = [];
    for (const n of stones) {
        // win[m]: does the player to move win from a pile of m stones? The empty pile loses.
        const win = new Array(n + 1).fill(false);
        for (let m = 1; m <= n; m++) {
            const moves = [1];
            for (let k = 2; k <= m; k += 2) moves.push(k);
            win[m] = moves.some((k) => !win[m - k]);
        }
        answers.push(win[n] ? 'First' : 'Second');
    }
    return answers;
}
