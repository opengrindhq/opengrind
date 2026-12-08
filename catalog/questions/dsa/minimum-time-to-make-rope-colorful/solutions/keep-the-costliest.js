/**
 * @param {string} colors
 * @param {number[]} neededTime
 * @return {number}
 */
function minCost(colors, neededTime) {
    const n = colors.length;
    let total = 0;
    let i = 0;
    while (i < n) {
        let j = i, sum = 0, best = 0;
        while (j < n && colors[j] === colors[i]) {
            sum += neededTime[j];
            best = Math.max(best, neededTime[j]);
            j++;
        }
        total += sum - best;
        i = j;
    }
    return total;
}
