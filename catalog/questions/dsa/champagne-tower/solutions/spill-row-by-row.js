/**
 * @param {number} poured
 * @param {number} queryRow
 * @param {number} queryGlass
 * @return {number}
 */
function champagneTower(poured, queryRow, queryGlass) {
    let inflow = [poured];  // everything that arrives in each glass of row r
    for (let r = 0; r < queryRow; r++) {
        const below = new Array(r + 2).fill(0);
        for (let c = 0; c <= r; c++) {
            const arrived = inflow[c];
            const extra = Math.max(0, arrived - 1);  // what the glass can't keep
            const half = extra / 2;
            below[c] += half;
            below[c + 1] += half;
        }
        inflow = below;
    }
    return Math.min(1, inflow[queryGlass]);
}
