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
    // Any two of the n - 1 places between neighbours work.
    if (k === 0) return ((n - 1) * (n - 2) / 2) % MOD;
    const share = k / 3;
    // Where the first piece's last one is, where the middle piece's ones start and end, and where the last piece's start.
    const end1 = ones[share - 1], start2 = ones[share];
    const end2 = ones[2 * share - 1], start3 = ones[2 * share];
    // A cut can fall right after the last one of a piece, or after any zero before the next one.
    const first = start2 - end1;
    const second = start3 - end2;
    const ways = (first * second) % MOD;
    return ways;
}
