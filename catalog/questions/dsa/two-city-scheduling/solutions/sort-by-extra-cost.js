function twoCitySchedCost(costs) {
    const n = costs.length / 2;
    // Start with everyone in city B, then move the n candidates whose move to city A costs the least extra.
    let total = 0;
    const extra = [];
    for (const [a, b] of costs) {
        total += b;
        extra.push(a - b);
    }
    extra.sort((x, y) => x - y);
    for (let i = 0; i < n; i++) {
        total += extra[i];
    }
    return total;
}
