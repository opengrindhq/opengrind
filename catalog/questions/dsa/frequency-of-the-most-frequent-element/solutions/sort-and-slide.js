/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxFrequency(nums, k) {
    const values = [...nums].sort((x, y) => x - y);
    let left = 0, total = 0, best = 0;
    for (let right = 0; right < values.length; right++) {
        total += values[right];
        while (values[right] * (right - left + 1) - total > k) {
            total -= values[left];
            left++;
        }
        best = Math.max(best, right - left + 1);
    }
    return best;
}
