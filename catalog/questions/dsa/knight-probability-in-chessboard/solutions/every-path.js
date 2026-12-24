/**
 * @param {number} n
 * @param {number} k
 * @param {number} row
 * @param {number} column
 * @return {number}
 */
function knightProbability(n, k, row, column) {
    const dr = [1, 2, 2, 1, -1, -2, -2, -1];
    const dc = [2, 1, -1, -2, -2, -1, 1, 2];

    function stayChance(r, c, jumpsLeft) {
        if (jumpsLeft === 0) return 1;
        let total = 0;
        for (let m = 0; m < 8; m++) {
            const nr = r + dr[m], nc = c + dc[m];
            if (nr >= 0 && nr < n && nc >= 0 && nc < n) {
                total += stayChance(nr, nc, jumpsLeft - 1);
            }
        }
        return total / 8;
    }

    const answer = stayChance(row, column, k);
    return answer;
}
