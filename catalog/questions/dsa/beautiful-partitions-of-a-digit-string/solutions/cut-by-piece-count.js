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
    // ways[i]: ways to split the first i digits into the pieces counted so far.
    let ways = new Array(n + 1).fill(0);
    ways[0] = 1;
    for (let piece = 1; piece <= k; piece++) {
        const before = ways;
        // prefix[i]: the sum of before[start] over starts below i whose digit is prime.
        const prefix = new Array(n + 1).fill(0);
        for (let start = 0; start < n; start++) {
            prefix[start + 1] = (prefix[start] + (isPrime(start) ? before[start] : 0)) % MOD;
        }
        ways = new Array(n + 1).fill(0);
        for (let end = minLength; end <= n; end++) {
            if (!isPrime(end - 1)) {
                // A later start would leave this piece shorter than minLength.
                const lastStart = end - minLength;
                const total = prefix[lastStart + 1];
                ways[end] = total;
            }
        }
    }
    return ways[n];
}
