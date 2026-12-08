function minEqualizeCost(a, b) {
    const diff = new Map();
    for (const x of a) diff.set(x, (diff.get(x) || 0) + 1);
    for (const y of b) diff.set(y, (diff.get(y) || 0) - 1);
    let total = 0;
    for (const [value, d] of diff) {
        if (d % 2 !== 0) return -1;
        total += Math.abs(d) / 2 * value;
    }
    return total;
}
