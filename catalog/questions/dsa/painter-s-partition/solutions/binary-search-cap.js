function minPaintTime(painters, boards, unitTime) {
    const paintersNeeded = (cap) => {
        let count = 1;
        let load = 0;
        for (const board of boards) {
            if (load + board > cap) {
                count++;
                load = board;
            } else {
                load += board;
            }
        }
        return count;
    };
    const total = boards.reduce((a, b) => a + b, 0);
    let lo = Math.max(...boards);
    let hi = total;
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo) / 2);
        const needed = paintersNeeded(mid);
        if (needed <= painters) {
            hi = mid; // mid works, so every larger cap does too; mid may still be the smallest
        } else {
            lo = mid + 1; // mid needs too many painters, so every smaller cap does too
        }
    }
    // The product can pass 2^53, so multiply as BigInt.
    return Number((BigInt(lo) * BigInt(unitTime)) % 10000003n);
}
