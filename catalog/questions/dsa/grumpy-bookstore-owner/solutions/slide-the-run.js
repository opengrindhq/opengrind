function maxSatisfied(customers, grumpy, minutes) {
    const n = customers.length;
    let base = 0, gain = 0, best = 0;
    for (let i = 0; i < n; i++) {
        if (grumpy[i] === 0) base += customers[i];
        if (grumpy[i] === 1) gain += customers[i];
        if (i >= minutes && grumpy[i - minutes] === 1) gain -= customers[i - minutes];
        if (i >= minutes - 1) best = Math.max(best, gain);
    }
    return base + best;
}
