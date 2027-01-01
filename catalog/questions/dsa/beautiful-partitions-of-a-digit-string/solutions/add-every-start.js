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
        ways = new Array(n + 1).fill(0);
        // This many pieces can't end before piece * minLength digits.
        for (let end = piece * minLength; end <= n; end++) {
            const lastStart = end - minLength;
            let total = 0;
            if (!isPrime(end - 1)) {
                for (let start = 0; start <= lastStart; start++) {
                    if (isPrime(start)) total += before[start];
                }
            }
            ways[end] = total % MOD;
        }
    }
    return ways[n];
}
