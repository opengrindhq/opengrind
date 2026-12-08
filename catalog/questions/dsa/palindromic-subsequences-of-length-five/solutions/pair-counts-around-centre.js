/**
 * @param {string} s
 * @return {number}
 */
function countPalindromes(s) {
    const MOD = 1000000007;
    const n = s.length;
    // before[k][a][b]: pairs of positions i < j < k with digits a then b.
    const before = new Array(n);
    const single = new Array(10).fill(0);
    let pair = Array.from({length: 10}, () => new Array(10).fill(0));
    for (let k = 0; k < n; k++) {
        const d = s.charCodeAt(k) - 48;
        before[k] = pair.map(row => row.slice());
        for (let a = 0; a < 10; a++) pair[a][d] += single[a];
        single[d]++;
    }
    let total = 0;
    const singleRight = new Array(10).fill(0);
    const pairRight = Array.from({length: 10}, () => new Array(10).fill(0));
    for (let k = n - 1; k >= 0; k--) {
        for (let a = 0; a < 10; a++) {
            for (let b = 0; b < 10; b++) {
                // each product is at most about 2.5e15, which a double holds exactly
                total = (total + before[k][a][b] * pairRight[b][a]) % MOD;
            }
        }
        const d = s.charCodeAt(k) - 48;
        for (let a = 0; a < 10; a++) pairRight[d][a] += singleRight[a];
        singleRight[d]++;
    }
    return total;
}
