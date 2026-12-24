function maxSatisfied(customers, grumpy, minutes) {
    const n = customers.length;
    // Visitors of calm minutes are happy whichever run is picked.
    let base = 0;
    for (let i = 0; i < n; i++) {
        if (grumpy[i] === 0) base += customers[i];
    }
    let gain = 0, best = 0;
    for (let i = 0; i < n; i++) {
        // The run now ends at minute i, so minute `old` drops out of it.
        const old = i - minutes;
        const enters = grumpy[i] === 1 ? customers[i] : 0;
        const leaves = old >= 0 && grumpy[old] === 1 ? customers[old] : 0;
        gain += enters - leaves;
        if (i >= minutes - 1) best = Math.max(best, gain);
    }
    return base + best;
}
