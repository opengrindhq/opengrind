/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countPartitions(nums, k) {
    const MOD = 1000000007;
    let total = 0;
    for (const v of nums) total += v;
    if (total < 2 * k) return 0;
    // small[s] counts the groups of small elements (each below k) whose sum is exactly s.
    const small = new Array(k).fill(0);
    small[0] = 1;
    for (const v of nums) {
        if (v >= k) continue;
        for (let s = k - 1; s >= v; s--) small[s] = (small[s] + small[s - v]) % MOD;
    }
    // A failing group sums to less than k, so it holds only small elements.
    let bad = 0;
    for (const c of small) bad = (bad + c) % MOD;
    let all = 1;
    for (let i = 0; i < nums.length; i++) all = (all * 2) % MOD;
    return ((all - 2 * bad) % MOD + MOD) % MOD;
}
