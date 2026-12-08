function minRepaintCost(colors, costs, pairs) {
    const n = colors.length;
    const parent = Array.from({length: n}, (_, i) => i);
    const root = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    for (const [a, b] of pairs) {
        const ra = root(a), rb = root(b);
        if (ra !== rb) parent[ra] = rb;
    }
    const groups = new Map();
    for (let i = 0; i < n; i++) {
        const r = root(i);
        if (!groups.has(r)) groups.set(r, new Map());
        const paint = groups.get(r);
        paint.set(colors[i], (paint.get(colors[i]) || 0) + costs[i]);
    }
    let total = 0;
    for (const paint of groups.values()) {
        let sum = 0, best = 0;
        for (const v of paint.values()) {
            sum += v;
            best = Math.max(best, v);
        }
        total += sum - best;
    }
    return total;
}
