function maxTaxiEarnings(n, rides) {
    const byEnd = Array.from({ length: n + 1 }, () => []);
    for (const [start, end, tip] of rides) {
        byEnd[end].push([start, end - start + tip]);
    }
    const best = new Array(n + 1).fill(0);
    for (let point = 1; point <= n; point++) {
        best[point] = best[point - 1];
        for (const [start, profit] of byEnd[point]) {
            best[point] = Math.max(best[point], best[start] + profit);
        }
    }
    return best[n];
}
