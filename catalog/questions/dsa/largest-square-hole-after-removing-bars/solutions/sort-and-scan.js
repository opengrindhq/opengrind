/**
 * @param {number} n
 * @param {number} m
 * @param {number[]} hBars
 * @param {number[]} vBars
 * @return {number}
 */
function largestSquareHole(n, m, hBars, vBars) {
    const height = widestGap(hBars);
    const width = widestGap(vBars);
    const side = Math.min(height, width);
    return side * side;
}

function widestGap(bars) {
    const values = [...bars].sort((a, b) => a - b);
    let best = 1; // with nothing taken out, a gap is one cell
    let run = 0;
    for (let i = 0; i < values.length; i++) {
        const line = values[i];
        if (i > 0 && line === values[i - 1] + 1) {
            run++; // the next line on the board, so the same gap grows
        } else {
            run = 1; // a line between them stays, so a new gap starts
        }
        const gap = run + 1;
        best = Math.max(best, gap);
    }
    return best;
}
