function maxSumDivThree(nums) {
    const neg = -Infinity;
    // best[r]: the largest sum so far that leaves remainder r (neg if there is none yet).
    const best = [0, neg, neg];
    for (const x of nums) {
        // Read from a copy, so x is added at most once.
        const before = best.slice();
        for (let r = 0; r < 3; r++) {
            if (before[r] === neg) continue;
            const total = before[r] + x;
            const t = (r + x) % 3;
            const held = best[t];
            best[t] = Math.max(held, total);
        }
    }
    return best[0];
}
