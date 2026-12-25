/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function getAverages(nums, k) {
    const n = nums.length;
    const size = 2 * k + 1;
    const avgs = new Array(n).fill(-1);
    // Only centres with k values on each side have an average; the rest stay -1.
    for (let centre = k; centre < n - k; centre++) {
        let window = 0;
        for (let j = centre - k; j <= centre + k; j++) {
            window += nums[j];
        }
        avgs[centre] = Math.floor(window / size);
    }
    return avgs;
}
