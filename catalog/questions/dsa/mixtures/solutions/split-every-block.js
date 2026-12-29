function minSmoke(colors) {
    const n = colors.length;
    // prefix[i]: the plain sum of the first i colors.
    const prefix = new Array(n + 1).fill(0);
    for (let p = 0; p < n; p++) prefix[p + 1] = prefix[p] + colors[p];
    // best[i][j]: the least smoke to merge potions i through j into one. A potion alone makes none.
    const best = Array.from({length: n}, () => new Array(n).fill(0));
    for (let length = 2; length <= n; length++) {
        for (let i = 0; i + length - 1 < n; i++) {
            const j = i + length - 1;
            let cheapest = Infinity;
            for (let k = i; k < j; k++) {
                // The last merge comes after potion k. Each side is one potion by then.
                const before = best[i][k];
                const after = best[k + 1][j];
                const left = (prefix[k + 1] - prefix[i]) % 100;
                const right = (prefix[j + 1] - prefix[k + 1]) % 100;
                const merge = left * right;
                const total = before + after + merge;
                cheapest = Math.min(cheapest, total);
            }
            best[i][j] = cheapest;
        }
    }
    return best[0][n - 1];
}
