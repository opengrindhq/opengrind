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
    let chance = Array.from({length: n}, () => new Array(n).fill(0));
    chance[row][column] = 1;
    for (let jump = 1; jump <= k; jump++) {
        const after = Array.from({length: n}, () => new Array(n).fill(0));
        for (let r = 0; r < n; r++) {
            for (let c = 0; c < n; c++) {
                const here = chance[r][c];
                if (here === 0) continue;
                const share = here / 8;
                let landed = 0;
                for (let m = 0; m < 8; m++) {
                    const nr = r + dr[m], nc = c + dc[m];
                    if (nr >= 0 && nr < n && nc >= 0 && nc < n) {
                        after[nr][nc] += share;
                        landed++;
                    }
                }
                // The shares that jumped off the board. No square gets them, so they are gone.
                const lost = share * (8 - landed);
            }
        }
        chance = after;
    }
    let total = 0;
    for (const line of chance) for (const v of line) total += v;
    return total;
}
