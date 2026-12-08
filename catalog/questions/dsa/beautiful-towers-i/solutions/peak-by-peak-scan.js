/**
 * @param {number[]} heights
 * @return {number}
 */
function maximumSumOfHeights(heights) {
    const n = heights.length;
    let best = 0;
    for (let peak = 0; peak < n; peak++) {
        let total = heights[peak];
        let low = heights[peak];
        // Walk left: each tower keeps no more than the lowest tower passed so far.
        for (let j = peak - 1; j >= 0; j--) {
            low = Math.min(low, heights[j]);
            total += low;
        }
        low = heights[peak];
        for (let j = peak + 1; j < n; j++) {
            low = Math.min(low, heights[j]);
            total += low;
        }
        best = Math.max(best, total);
    }
    return best;
}
