function maxSatisfied(customers, grumpy, minutes) {
    const n = customers.length;
    let best = 0;
    for (let start = 0; start + minutes <= n; start++) {
        // The run covers minutes start to start + minutes - 1. Score the whole day with it.
        let total = 0;
        for (let i = 0; i < n; i++) {
            if (grumpy[i] === 0 || (start <= i && i < start + minutes)) total += customers[i];
        }
        best = Math.max(best, total);
    }
    return best;
}
