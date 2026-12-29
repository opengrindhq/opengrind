function minTransportCost(weights, categories) {
    const zeros = [], ones = [];
    for (let i = 0; i < weights.length; i++) {
        (categories[i] === 0 ? zeros : ones).push(weights[i]);
    }
    if (zeros.length !== ones.length) return -1;
    zeros.sort((a, b) => a - b);
    ones.sort((a, b) => a - b);
    let total = 0;
    // The heaviest item left always sets a cost, so give it the heaviest partner left.
    for (let i = zeros.length - 1; i >= 0; i--) {
        const a = zeros[i], b = ones[i];
        const cost = Math.max(a, b);
        total += cost;
    }
    return total;
}
