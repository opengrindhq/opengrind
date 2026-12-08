function maxScore(n, k, stayScore, travelScore) {
    // best[c]: most points so far, with the traveler in city c at the start of the next day.
    let best = new Array(n).fill(0);
    for (let i = 0; i < k; i++) {
        const next = new Array(n);
        for (let c = 0; c < n; c++) {
            // Arriving in c: the best total from any city plus the move. A move to the same city is worth 0,
            // so it never beats staying and can stay in the loop.
            let arrive = -Infinity;
            for (let p = 0; p < n; p++) {
                arrive = Math.max(arrive, best[p] + travelScore[p][c]);
            }
            next[c] = Math.max(arrive, best[c] + stayScore[i][c]);
        }
        best = next;
    }
    return Math.max(...best);
}
