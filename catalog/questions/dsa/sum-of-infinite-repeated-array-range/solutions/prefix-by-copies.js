/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number[]}
 */
function repeatedRangeSums(nums, queries) {
    const mod = 1000000007n;
    const n = nums.length;
    const prefix = [0n];
    for (const v of nums) {
        prefix.push(prefix[prefix.length - 1] + BigInt(v));
    }
    const copySum = prefix[n];
    const upto = (x) => (BigInt(Math.floor(x / n)) * copySum + prefix[x % n]) % mod;
    return queries.map(([l, r]) => {
        let ans = (upto(r) - upto(l - 1)) % mod;
        if (ans < 0n) ans += mod;
        return Number(ans);
    });
}
