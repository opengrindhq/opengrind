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
        ways = new Array(k + 1).fill(0);
        // The number `size` is the largest so far. It makes a pair with each number after it: 0 to `most` of them.
        const most = size - 1;
        for (let j = 0; j <= k; j++) {
            const low = Math.max(0, j - most);
            let total = 0;
            for (let before = low; before <= j; before++) {
                total += old[before];
            }
            ways[j] = total % MOD;
        }
    }
    return ways[k];
}
