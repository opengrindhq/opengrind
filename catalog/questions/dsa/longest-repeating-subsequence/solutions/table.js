function longestRepeatingSubsequence(text) {
    const n = text.length;
    const best = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(0));
    for (let i = 1; i <= n; i++) {
        for (let j = 1; j <= n; j++) {
            if (i !== j && text[i - 1] === text[j - 1]) {
                best[i][j] = best[i - 1][j - 1] + 1;
            } else {
                best[i][j] = Math.max(best[i - 1][j], best[i][j - 1]);
            }
        }
    }
    return best[n][n];
}
