function maximizeTheProfit(n, offers) {
    const endingAt = Array.from({ length: n }, () => []); // endingAt[h]: the offers whose last house is h
    for (const [start, end, gold] of offers) {
        endingAt[end].push([start, gold]);
    }
    const best = new Array(n + 1).fill(0); // best[k]: the most gold from the first k houses
    for (let end = 0; end < n; end++) {
        best[end + 1] = best[end]; // no accepted offer ends at this house
        for (const [start, gold] of endingAt[end]) {
            const take = best[start] + gold; // the houses before this offer, then the offer
            best[end + 1] = Math.max(best[end + 1], take);
        }
    }
    return best[n];
}
