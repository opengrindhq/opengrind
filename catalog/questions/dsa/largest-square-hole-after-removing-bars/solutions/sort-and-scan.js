/**
 * @param {number} n
 * @param {number} m
 * @param {number[]} hBars
 * @param {number[]} vBars
 * @return {number}
 */
function largestSquareHole(n, m, hBars, vBars) {
    const longestRun = (bars) => {
        const values = [...bars].sort((a, b) => a - b);
        let best = 1, run = 1;
        for (let i = 1; i < values.length; i++) {
            run = values[i] === values[i - 1] + 1 ? run + 1 : 1;
            best = Math.max(best, run);
        }
        return best;
    };
    const side = Math.min(longestRun(hBars), longestRun(vBars)) + 1;
    return side * side;
}
