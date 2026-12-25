/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function kInversePairs(n, k) {
    const MOD = 1000000007;
    // ways[j] is how many arrangements of the numbers so far have j inverse pairs.
    // The number 1 alone has one arrangement, with no pairs.
    const single = new Array(k + 1).fill(0);
    single[0] = 1;
    let ways = single;
    for (let size = 2; size <= n; size++) {
        const old = ways;
        // running[i] is the sum of the first i counts of the old row.
        const running = new Array(k + 2).fill(0);
        for (let j = 0; j <= k; j++) {
            running[j + 1] = running[j] + old[j];
        }
        ways = new Array(k + 1).fill(0);
        // The number `size` is the largest so far. It makes a pair with each number after it: 0 to `most` of them.
        const most = size - 1;
        for (let j = 0; j <= k; j++) {
            // So the arrangement without it had from `low` to j pairs.
            const low = Math.max(0, j - most);
            const whole = running[j + 1];
            const cut = running[low];
            // Adding MOD keeps this right even if you reduce the running totals too.
            ways[j] = (((whole - cut) % MOD) + MOD) % MOD;
        }
    }
    return ways[k];
}
