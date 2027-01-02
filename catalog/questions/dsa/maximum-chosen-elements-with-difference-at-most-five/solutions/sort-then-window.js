/**
 * @param {number[]} heights
 * @return {number}
 */
function maxChosen(heights) {
    const values = [...heights].sort((a, b) => a - b);
    let best = 0, left = 0;
    for (let right = 0; right < values.length; right++) {
        // Drop the values more than 5 below the newest one.
        const lowest = values[right] - 5;
        while (values[left] < lowest) left++;
        const kept = right - left + 1;
        best = Math.max(best, kept);
    }
    return best;
}
