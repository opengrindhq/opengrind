function countHouses(n) {
    const ways = new Array(n + 1).fill(0);
    ways[0] = 1; // no cards: one way, build nothing
    const widest = Math.floor((n + 1) / 3); // the widest row that n cards can pay for
    for (let t = 1; t <= widest; t++) {
        const cost = 3 * t - 1;
        // Going down from n means each row size is used at most once.
        for (let total = n; total >= cost; total--) {
            const rest = total - cost;
            const skip = ways[total]; // houses without this row
            const take = ways[rest]; // houses that get this row underneath
            ways[total] = skip + take;
        }
    }
    return ways[n];
}
