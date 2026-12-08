function putMarbles(weights, k) {
    if (k === 1) return 0;
    const costs = [];
    for (let i = 0; i + 1 < weights.length; i++) {
        costs.push(weights[i] + weights[i + 1]);
    }
    costs.sort((a, b) => a - b);
    const cuts = k - 1;
    let total = 0;
    for (let i = 0; i < cuts; i++) {
        total += costs[costs.length - 1 - i] - costs[i];
    }
    return total;
}
