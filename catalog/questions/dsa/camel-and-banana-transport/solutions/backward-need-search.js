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
    let low = 0, high = bananas;
    while (low < high) {
        const mid = Math.floor((low + high + 1) / 2);
        const need = bananasNeeded(mid);
        if (need <= bananas) {
            low = mid; // mid can arrive, so fewer is never the most
        } else {
            high = mid - 1; // mid needs too many, so more does too
        }
    }
    return low;
}
