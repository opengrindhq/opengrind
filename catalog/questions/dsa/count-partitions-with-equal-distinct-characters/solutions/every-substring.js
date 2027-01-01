function countPartitions(s) {
    const MOD = 1000000007;
    const n = s.length;
    let total = 0;
    for (let d = 1; d <= 26; d++) {
        // f[i]: cuts of the first i characters where every piece has exactly d distinct characters.
        const f = new Array(n + 1).fill(0);
        f[0] = 1;
        for (let i = 1; i <= n; i++) {
            for (let j = 0; j < i; j++) {
                // The last piece runs from j to i - 1. Count its distinct characters from scratch.
                const letters = new Set();
                for (let k = j; k < i; k++) letters.add(s[k]);
                const distinct = letters.size;
                if (distinct === d) {
                    f[i] = (f[i] + f[j]) % MOD;
                }
            }
        }
        total = (total + f[n]) % MOD;
    }
    return total;
}
