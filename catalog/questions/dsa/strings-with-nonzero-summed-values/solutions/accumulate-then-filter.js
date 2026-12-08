function nonzeroSums(keys, values) {
    const totals = new Map();
    for (let i = 0; i < keys.length; i++) {
        totals.set(keys[i], (totals.get(keys[i]) || 0) + values[i]);
    }
    const out = [];
    for (const [key, total] of totals) {
        if (total !== 0) out.push(key);
    }
    out.sort();
    return out;
}
