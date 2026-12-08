/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function kInversePairs(n, k) {
    const MOD = 1000000007;
    // ways[j] counts the arrangements so far with j inverse pairs.
    let ways = new Array(k + 1).fill(0);
    ways[0] = 1;
    for (let size = 2; size <= n; size++) {
        // Adding `size` at the end creates t pairs, t from 0 to size - 1: sum the window of old counts.
        const running = new Array(k + 2).fill(0);
        for (let j = 0; j <= k; j++) {
            running[j + 1] = running[j] + ways[j];
        }
        const next = new Array(k + 1).fill(0);
        for (let j = 0; j <= k; j++) {
            const low = Math.max(0, j - (size - 1));
            next[j] = (((running[j + 1] - running[low]) % MOD) + MOD) % MOD;
        }
        ways = next;
    }
    return ways[k];
}
