function lcsOfThree(a, b, c) {
    const n = a.length, m = b.length, k = c.length;
    let prev = Array.from({length: m + 1}, () => new Array(k + 1).fill(0));
    for (let i = 1; i <= n; i++) {
        const cur = Array.from({length: m + 1}, () => new Array(k + 1).fill(0));
        for (let j = 1; j <= m; j++) {
            for (let t = 1; t <= k; t++) {
                if (a[i - 1] === b[j - 1] && b[j - 1] === c[t - 1]) {
                    cur[j][t] = prev[j - 1][t - 1] + 1;
                } else {
                    cur[j][t] = Math.max(prev[j][t], cur[j - 1][t], cur[j][t - 1]);
                }
            }
        }
        prev = cur;
    }
    return prev[m][k];
}
