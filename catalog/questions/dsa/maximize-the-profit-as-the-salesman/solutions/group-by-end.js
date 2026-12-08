function maximizeTheProfit(n, offers) {
    const endingAt = Array.from({ length: n }, () => []);
    for (const [start, end, gold] of offers) {
        endingAt[end].push([start, gold]);
    }
    const best = new Array(n + 1).fill(0);
    for (let end = 0; end < n; end++) {
        best[end + 1] = best[end];
        for (const [start, gold] of endingAt[end]) {
            best[end + 1] = Math.max(best[end + 1], best[start] + gold);
        }
    }
    return best[n];
}
