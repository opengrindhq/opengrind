function minCost(basket1, basket2) {
    const diff = new Map();
    for (const c of basket1) diff.set(c, (diff.get(c) || 0) + 1);
    for (const c of basket2) diff.set(c, (diff.get(c) || 0) - 1);
    const misplaced = [];
    for (const [cost, d] of diff) {
        if (Math.abs(d) % 2 !== 0) return -1;
        for (let t = 0; t < Math.abs(d) / 2; t++) misplaced.push(cost);
    }
    let cheapest = Infinity;
    for (const c of basket1) cheapest = Math.min(cheapest, c);
    for (const c of basket2) cheapest = Math.min(cheapest, c);
    const detour = 2 * cheapest;
    misplaced.sort((a, b) => a - b);
    // Every swap settles two misplaced fruits, so only the cheaper half is ever paid for.
    const swaps = misplaced.length / 2;
    let total = 0;
    for (let i = 0; i < swaps; i++) {
        const price = Math.min(misplaced[i], detour);
        total += price;
    }
    return total;
}
