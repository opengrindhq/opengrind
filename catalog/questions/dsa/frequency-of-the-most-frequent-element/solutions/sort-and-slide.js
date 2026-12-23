/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxFrequency(nums, k) {
    const values = [...nums].sort((x, y) => x - y);
    let left = 0, total = 0, best = 0;
    for (let right = 0; right < values.length; right++) {
        const target = values[right];
        total += target;
        let size = right - left + 1;
        // The steps to raise every value in the window to the target, its largest value.
        let cost = target * size - total;
        while (cost > k) {
            total -= values[left];
            left++;
            size--;
            cost = target * size - total;
        }
        best = Math.max(best, size);
    }
    return best;
}
