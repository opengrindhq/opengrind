function maxSum(n) {
    const best = new Array(n + 1).fill(0);
    for (let v = 1; v <= n; v++) {
        best[v] = Math.max(v, best[Math.floor(v / 2)] + best[Math.floor(v / 3)] + best[Math.floor(v / 4)]);
    }
    return best[n];
}
