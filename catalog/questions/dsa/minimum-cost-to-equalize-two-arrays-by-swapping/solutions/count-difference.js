function minEqualizeCost(a, b) {
    const counts = new Map();
    for (const x of a) counts.set(x, (counts.get(x) || 0) + 1);
    for (const y of b) counts.set(y, (counts.get(y) || 0) - 1);
    let total = 0;
    for (const [value, diff] of counts) {
        if (diff % 2 !== 0) return -1;
        const gap = Math.abs(diff);
        const crossing = gap / 2;
        const cost = crossing * value;
        total += cost;
    }
    return total;
}
