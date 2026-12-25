function lcsOfThree(a, b, c) {
    const n = a.length, m = b.length, k = c.length;
    // prev[j][t]: the answer for the first i - 1 letters of a, the first j of b and the first t of c.
    // An empty beginning shares nothing, so row 0 and column 0 stay 0 in every layer.
    let prev = Array.from({length: m + 1}, () => new Array(k + 1).fill(0));
    for (let i = 1; i <= n; i++) {
        const x = a[i - 1];
        const cur = Array.from({length: m + 1}, () => new Array(k + 1).fill(0));
        for (let j = 1; j <= m; j++) {
            const y = b[j - 1];
            for (let t = 1; t <= k; t++) {
                const z = c[t - 1];
                const same = x === y && y === z;
                const shorter = prev[j - 1][t - 1];
                const dropA = prev[j][t], dropB = cur[j - 1][t], dropC = cur[j][t - 1];
                if (same) {
                    // All three end in the same letter: end the shared string with it.
                    cur[j][t] = shorter + 1;
                } else {
                    // At least one newest letter goes unused, so drop the one that costs least.
                    cur[j][t] = Math.max(dropA, dropB, dropC);
                }
            }
        }
        prev = cur;
    }
    return prev[m][k];
}
