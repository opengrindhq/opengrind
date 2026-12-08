function minTransportCost(weights, categories) {
    const zeros = [], ones = [];
    for (let i = 0; i < weights.length; i++) {
        (categories[i] === 0 ? zeros : ones).push(weights[i]);
    }
    if (zeros.length !== ones.length) return -1;
    zeros.sort((a, b) => a - b);
    ones.sort((a, b) => a - b);
    let total = 0;
    for (let i = 0; i < zeros.length; i++) {
        total += Math.max(zeros[i], ones[i]);
    }
    return total;
}
