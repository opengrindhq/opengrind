/**
 * @param {number[]} nums
 * @param {number} p
 * @return {number}
 */
function minimizeMax(nums, p) {
    const values = [...nums].sort((a, b) => a - b);
    let low = 0, high = values[values.length - 1] - values[0];
    while (low < high) {
        const limit = Math.floor((low + high) / 2);
        // Pair each value with the next one whenever their gap fits. No other choice makes more pairs.
        let pairs = 0;
        let i = 0;
        while (i + 1 < values.length) {
            const left = values[i];
            const right = values[i + 1];
            const gap = right - left;
            if (gap <= limit) {
                pairs++;
                i += 2; // both values are used
            } else {
                i++;
            }
        }
        if (pairs >= p) {
            high = limit; // every bigger limit works too; this one may still be the smallest
        } else {
            low = limit + 1; // too small, so every smaller limit is too
        }
    }
    return low;
}
