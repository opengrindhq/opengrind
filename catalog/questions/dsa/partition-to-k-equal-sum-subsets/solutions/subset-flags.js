/**
 * @param {number[]} nums
 * @param {number} k
 * @return {boolean}
 */
function canPartitionKSubsets(nums, k) {
    const total = nums.reduce((a, b) => a + b, 0);
    if (total % k !== 0) return false;
    const target = total / k;
    const n = nums.length;
    // sums[m]: the total of the numbers picked by the subset m.
    const sums = new Array(1 << n).fill(0);
    for (let m = 1; m < (1 << n); m++) {
        for (let i = 0; i < n; i++) {
            if ((m >> i) & 1) {
                sums[m] = sums[m ^ (1 << i)] + nums[i];
                break;
            }
        }
    }
    // reachable[m]: the numbers in m can be lined up so that no group ever runs past the target.
    const reachable = new Array(1 << n).fill(false);
    reachable[0] = true;
    for (let m = 0; m < (1 << n); m++) {
        if (!reachable[m]) continue;
        const filled = sums[m] % target; // what the open group holds
        const room = target - filled;
        for (let i = 0; i < n; i++) {
            if (((m >> i) & 1) === 0 && nums[i] <= room) {
                reachable[m | (1 << i)] = true;
            }
        }
    }
    return reachable[(1 << n) - 1];
}
