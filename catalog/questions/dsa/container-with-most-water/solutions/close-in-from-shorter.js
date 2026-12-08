/**
 * @param {number[]} heights
 * @return {number}
 */
function maxWater(heights) {
    let left = 0, right = heights.length - 1;
    let best = 0;
    while (left < right) {
        best = Math.max(best, (right - left) * Math.min(heights[left], heights[right]));
        // Every tank using the shorter wall with a partner closer in is narrower and no taller.
        if (heights[left] <= heights[right]) {
            left++;
        } else {
            right--;
        }
    }
    return best;
}
