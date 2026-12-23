function putMarbles(weights, k) {
    if (k === 1) return 0;
    // A cut between two marbles adds both of their weights to the score.
    const costs = [];
    for (let i = 0; i + 1 < weights.length; i++) {
        const left = weights[i], right = weights[i + 1];
        const cost = left + right;
        costs.push(cost);
    }
    const ranked = [...costs].sort((a, b) => a - b);
    const cuts = k - 1;
    let top_sum = 0, bottom_sum = 0;
    for (let j = 0; j < cuts; j++) {
        const top = ranked[ranked.length - 1 - j];
        const bottom = ranked[j];
        top_sum += top;
        bottom_sum += bottom;
    }
    return top_sum - bottom_sum;
}
