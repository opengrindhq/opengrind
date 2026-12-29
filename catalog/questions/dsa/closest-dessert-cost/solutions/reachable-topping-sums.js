function closestCost(baseCosts, toppingCosts, target) {
    // The closest single base is d away from target. A topping sum past target + d makes a
    // dessert strictly worse than that base, so the table stops there.
    let d = Infinity;
    for (const base of baseCosts) d = Math.min(d, Math.abs(base - target));
    const cap = target + d;
    let reach = new Array(cap + 1).fill(false); // reach[x]: the toppings so far can add up to exactly x
    reach[0] = true;
    for (let i = 0; i < toppingCosts.length; i++) {
        const cost = toppingCosts[i];
        const after = new Array(cap + 1).fill(false);
        for (let x = 0; x <= cap; x++) {
            if (!reach[x]) continue;
            for (let count = 0; count <= 2; count++) {
                const y = x + count * cost;
                if (y <= cap) after[y] = true;
            }
        }
        reach = after;
    }
    let best = baseCosts[0];
    for (const base of baseCosts) {
        for (let x = 0; x <= cap; x++) {
            if (!reach[x]) continue;
            const total = base + x;
            const bestGap = Math.abs(best - target);
            const gap = Math.abs(total - target);
            // Closest to target first; on a tie, the lower total.
            if (gap < bestGap || (gap === bestGap && total < best)) best = total;
        }
    }
    return best;
}
