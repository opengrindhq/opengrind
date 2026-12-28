function maxTaxiEarnings(n, rides) {
    // byEnd[p] holds [pickup point, profit] for every ride that gets off at point p.
    const byEnd = Array.from({ length: n + 1 }, () => []);
    for (const [start, end, tip] of rides) {
        byEnd[end].push([start, end - start + tip]);
    }
    const best = new Array(n + 1).fill(0); // best[p]: the most money by point p; best[0] is a spare 0
    for (let point = 1; point <= n; point++) {
        const kept = best[point - 1]; // nobody gets off here
        best[point] = kept;
        for (const [start, profit] of byEnd[point]) {
            const total = best[start] + profit; // this ride is the last one
            best[point] = Math.max(best[point], total);
        }
    }
    return best[n];
}
