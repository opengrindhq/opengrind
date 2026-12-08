/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function countTriplets(nums, target) {
    const sorted = [...nums].sort((a, b) => a - b);
    const n = sorted.length;
    let total = 0;
    for (let i = 0; i + 2 < n; i++) {
        let left = i + 1, right = n - 1;
        while (left < right) {
            if (sorted[i] + sorted[left] + sorted[right] < target) {
                total += right - left;  // every right position from left + 1 to right also works
                left++;
            } else {
                right--;
            }
        }
    }
    return total;
}
