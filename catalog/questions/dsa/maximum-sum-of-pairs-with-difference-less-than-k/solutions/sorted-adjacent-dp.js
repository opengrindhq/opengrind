function maxClosePairSum(arr, k) {
    const s = [...arr].sort((a, b) => a - b);
    const n = s.length;
    const best = new Array(n + 1).fill(0);
    for (let i = 1; i <= n; i++) {
        best[i] = best[i - 1];
        if (i >= 2 && s[i - 1] - s[i - 2] < k) {
            best[i] = Math.max(best[i], best[i - 2] + s[i - 1] + s[i - 2]);
        }
    }
    return best[n];
}
