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
    for (let j = n - 2; j >= 0; j--) {
        if (nums[j] < nums[j + 1]) {
            starting[j] = starting[j + 1] + 1;
        }
    }
    let best = 0;
    for (let cut = 1; cut < n; cut++) {
        const left = ending[cut - 1];
        const right = starting[cut];
        // The second block starts at position cut, so one run ends just before the cut and one starts there.
        // Both blocks must fit, so the shorter run decides.
        const k = Math.min(left, right);
        best = Math.max(best, k);
    }
    return best;
}
