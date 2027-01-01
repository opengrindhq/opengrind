function maxBananas(bananas, capacity, distance) {
    // Bananas needed at the start so that count arrive, or the first need above the stock.
    const bananasNeeded = (count) => {
        let need = count;
        for (let step = 0; step < distance; step++) {
            // A trip that comes back drops capacity - 2, and the last drops capacity - 1. Round up.
            const trips = Math.max(1, Math.ceil((need - 1) / (capacity - 2)));
            const eaten = 2 * trips - 1; // trips forward and trips - 1 back, one banana each
            need += eaten;
            if (need > bananas) break;
        }
        return need;
    };
    let best = 0;
    while (best < bananas) {
        const count = best + 1;
        const need = bananasNeeded(count);
        if (need > bananas) {
            break;
        }
        best = count;
    }
    return best;
}
