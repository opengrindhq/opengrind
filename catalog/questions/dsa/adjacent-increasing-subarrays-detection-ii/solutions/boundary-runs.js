/**
 * @param {number[]} nums
 * @return {number}
 */
function maxIncreasingSubarrays(nums) {
    const n = nums.length;
    // ending[i]: length of the strictly increasing run that ends at position i.
    const ending = new Array(n).fill(1);
    for (let i = 1; i < n; i++) {
        if (nums[i - 1] < nums[i]) {
            ending[i] = ending[i - 1] + 1;
        }
    }
    // starting[i]: length of the strictly increasing run that starts at position i.
    const starting = new Array(n).fill(1);
    for (let i = n - 2; i >= 0; i--) {
        if (nums[i] < nums[i + 1]) {
            starting[i] = starting[i + 1] + 1;
        }
    }
    let best = 0;
    for (let j = 1; j < n; j++) {
        best = Math.max(best, Math.min(ending[j - 1], starting[j]));
    }
    return best;
}
