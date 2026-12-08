/**
 * @param {number} poured
 * @param {number} queryRow
 * @param {number} queryGlass
 * @return {number}
 */
function champagneTower(poured, queryRow, queryGlass) {
    let inflow = [poured];
    for (let r = 0; r < queryRow; r++) {
        const outflow = new Array(inflow.length + 1).fill(0);
        for (let c = 0; c < inflow.length; c++) {
            const half = Math.max(0, inflow[c] - 1) / 2;
            outflow[c] += half;
            outflow[c + 1] += half;
        }
        inflow = outflow;
    }
    return Math.min(1, inflow[queryGlass]);
}
