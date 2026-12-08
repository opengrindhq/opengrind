function minScoreTriangulation(values) {
    const n = values.length;
    const best = Array.from({ length: n }, () => new Array(n).fill(0));
    for (let length = 2; length < n; length++) {
        for (let i = 0; i + length < n; i++) {
            const j = i + length;
            let cheapest = Infinity;
            for (let k = i + 1; k < j; k++) {
                cheapest = Math.min(cheapest, best[i][k] + best[k][j] + values[i] * values[k] * values[j]);
            }
            best[i][j] = cheapest;
        }
    }
    return best[0][n - 1];
}
