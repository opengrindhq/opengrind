function closestCost(baseCosts, toppingCosts, target) {
    let best = baseCosts[0];

    function choose(i, total) {
        if (i === toppingCosts.length || total >= target) {
            // Every topping is decided, or the target is reached and more toppings only move away from it.
            const bestGap = Math.abs(best - target);
            const gap = Math.abs(total - target);
            // Closest to target first; on a tie, the lower total.
            if (gap < bestGap || (gap === bestGap && total < best)) best = total;
            return;
        }
        const cost = toppingCosts[i];
        for (let count = 0; count <= 2; count++) {
            choose(i + 1, total + count * cost);
        }
    }

    for (const base of baseCosts) choose(0, base);
    return best;
}
