/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function getAverages(nums, k) {
    const n = nums.length;
    const size = 2 * k + 1;
    const avgs = new Array(n).fill(-1);
    if (size > n) {
        return avgs;
    }
    // Totals stay far below 2^53, so plain numbers are exact here.
    let window = 0;
    for (let j = 0; j < size; j++) {
        window += nums[j];
    }
    avgs[k] = Math.floor(window / size);
    for (let centre = k + 1; centre < n - k; centre++) {
        const entering = nums[centre + k];
        const leaving = nums[centre - k - 1];
        window += entering - leaving;
        avgs[centre] = Math.floor(window / size);
    }
    return avgs;
}
