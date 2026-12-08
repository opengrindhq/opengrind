function minPaintTime(painters, boards, unitTime) {
    const needed = (cap) => {
        let count = 1;
        let load = 0;
        for (const c of boards) {
            if (load + c > cap) {
                count++;
                load = c;
            } else {
                load += c;
            }
        }
        return count;
    };
    let lo = Math.max(...boards);
    let hi = boards.reduce((a, b) => a + b, 0);
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo) / 2);
        if (needed(mid) <= painters) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    // The product can pass 2^53, so multiply as BigInt.
    return Number((BigInt(lo) * BigInt(unitTime)) % 10000003n);
}
