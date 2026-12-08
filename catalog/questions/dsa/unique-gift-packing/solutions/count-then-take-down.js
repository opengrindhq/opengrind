function maxPacked(items) {
    const count = new Map();
    for (const x of items) {
        count.set(x, (count.get(x) || 0) + 1);
    }
    const freqs = [...count.values()].sort((a, b) => b - a);
    let total = 0;
    let cap = items.length;
    for (const f of freqs) {
        const take = Math.min(f, cap);
        if (take <= 0) {
            break;
        }
        total += take;
        cap = take - 1;
    }
    return total;
}
