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
    // small[s] counts the groups with a sum of exactly s, for every s below k.
    const small = new Array(k).fill(0);
    small[0] = 1;  // the empty group
    for (const v of nums) {
        if (v >= k) continue;  // a group below k can't hold v
        // Going down, small[rest] has not counted v yet, so each element is used at most once.
        for (let s = k - 1; s >= v; s--) {
            const rest = s - v;
            const skip = small[s];     // v stays out of the group
            const take = small[rest];  // v goes into the group
            small[s] = (skip + take) % MOD;
        }
    }
    let allSplits = 1;
    for (let i = 0; i < nums.length; i++) allSplits = (allSplits * 2) % MOD;
    let bad = 0;  // the splits where group one is below k
    for (const ways of small) bad = (bad + ways) % MOD;
    const oneOk = (allSplits - bad + MOD) % MOD;  // the splits where group one reaches k
    const great = (oneOk - bad + MOD) % MOD;  // of those, drop the splits where group two is below k
    return great;
}
