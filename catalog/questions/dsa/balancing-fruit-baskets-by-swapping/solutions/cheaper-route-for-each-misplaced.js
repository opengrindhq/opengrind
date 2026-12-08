function minCost(basket1, basket2) {
    const diff = new Map();
    for (const c of basket1) diff.set(c, (diff.get(c) || 0) + 1);
    for (const c of basket2) diff.set(c, (diff.get(c) || 0) - 1);
    const misplaced = [];
    for (const [cost, d] of diff) {
        if (Math.abs(d) % 2 !== 0) return -1;
        for (let t = 0; t < Math.abs(d) / 2; t++) misplaced.push(cost);
    }
    if (misplaced.length === 0) return 0;
    let cheapest = Infinity;
    for (const c of basket1) cheapest = Math.min(cheapest, c);
    for (const c of basket2) cheapest = Math.min(cheapest, c);
    misplaced.sort((a, b) => a - b);
    let cost = 0;
    for (let i = 0; i < misplaced.length / 2; i++) {
        cost += Math.min(misplaced[i], 2 * cheapest);
    }
    return cost;
}
