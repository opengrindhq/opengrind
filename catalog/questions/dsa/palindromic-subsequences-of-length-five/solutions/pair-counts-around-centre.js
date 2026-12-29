/**
 * @param {string} s
 * @return {number}
 */
function countPalindromes(s) {
    const MOD = 1000000007;
    const n = s.length;
    // before[k][a][b]: pairs of positions i < j < k holding digit a, then digit b.
    const before = new Array(n);
    const single = new Array(10).fill(0);
    const pair = Array.from({length: 10}, () => new Array(10).fill(0));
    for (let i = 0; i < n; i++) {
        const d = s.charCodeAt(i) - 48;
        before[i] = pair.map(row => row.slice());
        // Every earlier a makes one new pair with this d.
        for (let a = 0; a < 10; a++) pair[a][d] += single[a];
        single[d]++;
    }
    let total = 0;
    const singleRight = new Array(10).fill(0);
    // pairRight[b][a]: pairs of positions after the middle k holding digit b, then digit a.
    const pairRight = Array.from({length: 10}, () => new Array(10).fill(0));
    for (let k = n - 1; k >= 0; k--) {
        const left = before[k];
        // The left side reads a then b, so the right side must read b then a.
        // One middle makes at most about 1.6e14 palindromes, which a double holds exactly.
        let here = 0;
        for (let a = 0; a < 10; a++) {
            for (let b = 0; b < 10; b++) {
                here += left[a][b] * pairRight[b][a];
            }
        }
        total = (total + here) % MOD;
        // The middle moves left, so its digit c now stands before every digit on the right.
        const c = s.charCodeAt(k) - 48;
        for (let a = 0; a < 10; a++) pairRight[c][a] += singleRight[a];
        singleRight[c]++;
    }
    return total;
}
