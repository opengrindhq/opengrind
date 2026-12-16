/**
 * @param {number[]} heights
 * @return {number}
 */
function maxWater(heights) {
    let best = 0;
    const n = heights.length;
    for (let left = 0; left < n; left++) {
        for (let right = left + 1; right < n; right++) {
            best = Math.max(best, (right - left) * Math.min(heights[left], heights[right]));
        }
    }
    return best;
}
