function closestCost(baseCosts, toppingCosts, target) {
    // The closest single base is d away from target. A topping total past target + d
    // is strictly worse than that base, so the table stops there.
    let d = Infinity;
    for (const b of baseCosts) d = Math.min(d, Math.abs(b - target));
    const cap = target + d;
    let reach = new Array(cap + 1).fill(false);
    reach[0] = true;
    for (const c of toppingCosts) {
        const next = new Array(cap + 1).fill(false);
        for (let x = 0; x <= cap; x++) {
            if (!reach[x]) continue;
            for (let j = 0; j <= 2; j++) {
                const y = x + j * c;
                if (y <= cap) next[y] = true;
            }
        }
        reach = next;
    }
    let best = -1;
    for (const b of baseCosts) {
        for (let t = 0; t <= cap; t++) {
            if (!reach[t]) continue;
            const total = b + t;
            // Closest to target first; on a tie, the lower total.
            if (best < 0 || Math.abs(total - target) < Math.abs(best - target) ||
                (Math.abs(total - target) === Math.abs(best - target) && total < best)) {
                best = total;
            }
        }
    }
    return best;
}
