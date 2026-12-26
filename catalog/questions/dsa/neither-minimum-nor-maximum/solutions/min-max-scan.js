/**
 * @param {number[]} nums
 * @return {number}
 */
function findNonMinOrMax(nums) {
    const low = Math.min(...nums);
    const high = Math.max(...nums);
    // Strictly between the two: neither the smallest nor the largest.
    for (const x of nums) {
        if (x > low && x < high) {
            return x;
        }
    }
    return -1;
}
