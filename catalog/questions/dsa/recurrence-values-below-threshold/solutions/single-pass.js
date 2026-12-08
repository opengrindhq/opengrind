function recurrenceValuesBelowThreshold(a, b, k, m) {
    const out = [];
    let s = 0;
    for (const x of a) {
        s = (x * s + b) % m;
        if (s <= k) out.push(s);
    }
    return out;
}
