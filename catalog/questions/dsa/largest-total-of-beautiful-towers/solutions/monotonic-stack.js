// totals[i]: the largest sum of a row that never drops up to position i, with each tower under its limit.
function risingTotals(heights) {
    const totals = new Array(heights.length);
    const stack = [];  // [height, towers covered], tallest on top
    let total = 0;
    for (let i = 0; i < heights.length; i++) {
        const h = heights[i];
        let covered = 1;
        // Towers that stand taller than the new limit must come down to it.
        while (stack.length > 0 && stack[stack.length - 1][0] >= h) {
            const [topH, topC] = stack.pop();
            total -= topH * topC;
            covered += topC;
        }
        stack.push([h, covered]);
        total += h * covered;
        totals[i] = total;
    }
    return totals;
}

function maxMountainSum(maxHeights) {
    const n = maxHeights.length;
    const left = risingTotals(maxHeights);
    const right = risingTotals([...maxHeights].reverse());
    let best = 0;
    for (let i = 0; i < n; i++) {
        best = Math.max(best, left[i] + right[n - 1 - i] - maxHeights[i]);
    }
    return best;
}
