function recurrenceValuesBelowThreshold(a, b, k, m) {
    const out = [];
    for (let i = 0; i < a.length; i++) {
        let running = 0; // start over for every position
        for (let j = 0; j <= i; j++) {
            const total = a[j] * running + b;
            running = total % m;
        }
        if (running <= k) out.push(running);
    }
    return out;
}
