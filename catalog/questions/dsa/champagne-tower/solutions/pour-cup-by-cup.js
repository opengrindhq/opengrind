/**
 * @param {number} poured
 * @param {number} queryRow
 * @param {number} queryGlass
 * @return {number}
 */
function champagneTower(poured, queryRow, queryGlass) {
    const glasses = [];
    for (let r = 0; r <= queryRow; r++) glasses.push(new Array(r + 1).fill(0));
    for (let cup = 1; cup <= poured; cup++) {
        glasses[0][0] += 1;
        // Settle from the top down: every glass over one cup passes its extra on.
        for (let r = 0; r < queryRow; r++) {
            for (let c = 0; c <= r; c++) {
                const extra = glasses[r][c] - 1;
                if (extra > 0) {
                    const half = extra / 2;
                    glasses[r][c] = 1;
                    glasses[r + 1][c] += half;
                    glasses[r + 1][c + 1] += half;
                }
            }
        }
    }
    return Math.min(1, glasses[queryRow][queryGlass]);
}
