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
    let best = 1; // with nothing taken out, a gap is one cell
    for (const first of bars) {
        let last = first;
        while (bars.includes(last + 1)) { // reads the whole list to find the next line
            last++;
        }
        const gap = last - first + 2; // from line first - 1 to line last + 1
        best = Math.max(best, gap);
    }
    return best;
}
