/**
 * @param {string} colors
 * @param {number[]} neededTime
 * @return {number}
 */
function minCost(colors, neededTime) {
    const n = colors.length;
    let total = 0;
    let i = 0; // where the current run starts
    while (i < n) {
        const color = colors[i];
        let keep = i; // the costliest balloon of this run so far
        let runSum = 0;
        let j = i;
        while (j < n && colors[j] === color) {
            runSum += neededTime[j];
            if (neededTime[j] > neededTime[keep]) keep = j;
            j++;
        }
        // One balloon of the run stays. All the others come off.
        const runMax = neededTime[keep];
        const runCost = runSum - runMax;
        total += runCost;
        i = j;
    }
    return total;
}
