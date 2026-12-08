/**
 * @param {string} s
 * @return {number}
 */
function numWays(s) {
    const MOD = 1000000007;
    const n = s.length;
    const ones = [];
    for (let i = 0; i < n; i++) {
        if (s[i] === '1') ones.push(i);
    }
    const k = ones.length;
    if (k % 3 !== 0) return 0;
    if (k === 0) return ((n - 1) * (n - 2) / 2) % MOD;
    const share = k / 3;
    const first = ones[share] - ones[share - 1];
    const second = ones[2 * share] - ones[2 * share - 1];
    return (first * second) % MOD;
}
