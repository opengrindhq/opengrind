function minSmoke(colors) {
    const n = colors.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + colors[i];
    const color = (i, j) => (prefix[j + 1] - prefix[i]) % 100;
    const best = Array.from({length: n}, () => new Array(n).fill(0));
    for (let len = 2; len <= n; len++) {
        for (let i = 0; i + len - 1 < n; i++) {
            const j = i + len - 1;
            let b = Infinity;
            for (let k = i; k < j; k++) {
                b = Math.min(b, best[i][k] + best[k + 1][j] + color(i, k) * color(k + 1, j));
            }
            best[i][j] = b;
        }
    }
    return best[0][n - 1];
}
