function nonzeroSums(keys, values) {
    const totals = new Map();
    for (let i = 0; i < keys.length; i++) {
        totals.set(keys[i], (totals.get(keys[i]) || 0) + values[i]);
    }
    const kept = [];
    for (const [name, total] of totals) {
        if (total !== 0) kept.push(name);
    }
    kept.sort();
    return kept;
}
