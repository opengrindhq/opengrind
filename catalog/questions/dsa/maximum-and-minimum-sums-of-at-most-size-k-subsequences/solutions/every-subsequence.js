/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minMaxSums(nums, k) {
    const MOD = 1000000007;
    const n = nums.length;

    // The sum for the subsequence that ends at `last`, and for every longer one that starts with it.
    const extend = (last, size, low, high) => {
        let share = low + high;
        if (size < k) {
            for (let nxt = last + 1; nxt < n; nxt++) {
                const value = nums[nxt];
                share += extend(nxt, size + 1, Math.min(low, value), Math.max(high, value));
            }
        }
        return share % MOD;
    };

    let total = 0;
    for (let first = 0; first < n; first++) {
        const added = extend(first, 1, nums[first], nums[first]);
        total = (total + added) % MOD;
    }
    return total;
}
