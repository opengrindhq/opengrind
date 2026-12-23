/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxFrequency(nums, k) {
    const values = [...nums].sort((x, y) => x - y);
    let best = 0;
    for (let right = 0; right < values.length; right++) {
        const target = values[right];
        let cost = 0, size = 0;
        for (let left = right; left >= 0; left--) {
            // values[left] joins the group: it needs this many steps to reach the target.
            cost += target - values[left];
            if (cost > k) break;
            size = right - left + 1;
        }
        best = Math.max(best, size);
    }
    return best;
}
