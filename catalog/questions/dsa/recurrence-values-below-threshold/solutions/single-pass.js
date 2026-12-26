function recurrenceValuesBelowThreshold(a, b, k, m) {
    const out = [];
    let running = 0;
    for (const x of a) {
        const total = x * running + b;
        running = total % m;
        if (running <= k) out.push(running);
    }
    return out;
}
