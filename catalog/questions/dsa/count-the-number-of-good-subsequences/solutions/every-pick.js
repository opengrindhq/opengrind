/**
 * @param {string} s
 * @return {number}
 */
function countGoodSubsequences(s) {
    const MOD = 1000000007;
    const n = s.length;
    let total = 0;
    // Bit i of mask says whether position i is taken.
    for (let mask = 1; mask < 2 ** n; mask++) {
        const taken = [];
        for (let i = 0; i < n; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) taken.push(i);
        }
        const uses = new Map();
        for (const i of taken) uses.set(s[i], (uses.get(s[i]) || 0) + 1);
        const most = Math.max(...uses.values());
        const least = Math.min(...uses.values());
        if (most === least) total++;
    }
    return total % MOD;
}
