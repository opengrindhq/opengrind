function minRepaintCost(colors, costs, pairs) {
    const n = colors.length;
    const parent = Array.from({length: n}, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    for (const [a, b] of pairs) {
        const ra = find(a), rb = find(b);
        if (ra !== rb) parent[ra] = rb;
    }
    const groups = new Map(); // root -> {color: what keeping that color saves}
    for (let i = 0; i < n; i++) {
        const root = find(i);
        const color = colors[i];
        if (!groups.has(root)) groups.set(root, new Map());
        const tally = groups.get(root);
        const saved = (tally.get(color) || 0) + costs[i];
        tally.set(color, saved);
    }
    let total = 0;
    for (const savings of groups.values()) {
        let whole = 0, kept = 0;
        for (const saved of savings.values()) {
            whole += saved;
            kept = Math.max(kept, saved);
        }
        const repaint = whole - kept;
        total += repaint;
    }
    return total;
}
