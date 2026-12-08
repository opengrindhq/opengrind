/**
 * @param {string} s
 * @param {number} k
 * @param {number} minLength
 * @return {number}
 */
function beautifulPartitions(s, k, minLength) {
    const MOD = 1000000007;
    const n = s.length;
    const isPrime = (i) => '2357'.includes(s[i]);
    let ways = new Array(n + 1).fill(0);
    ways[0] = 1;
    for (let piece = 0; piece < k; piece++) {
        // prefix[i]: the sum of ways[a] over starts a < i whose digit is prime.
        const prefix = new Array(n + 1).fill(0);
        for (let a = 0; a < n; a++) {
            prefix[a + 1] = (prefix[a] + (isPrime(a) ? ways[a] : 0)) % MOD;
        }
        const next = new Array(n + 1).fill(0);
        for (let i = minLength; i <= n; i++) {
            if (!isPrime(i - 1)) next[i] = prefix[i - minLength + 1];
        }
        ways = next;
    }
    return ways[n];
}
