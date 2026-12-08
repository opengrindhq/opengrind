class SparseMatrix {
    constructor(rows, cols, entries) {
        this.values = new Map();
        for (const [r, c, v] of entries) this.values.set(r * 1000 + c, v);
    }

    add(other) {
        const total = new Map(this.values);
        for (const [r, c, v] of other) total.set(r * 1000 + c, (total.get(r * 1000 + c) ?? 0) + v);
        return this.triples(total);
    }

    multiply(other, otherCols) {
        const byRow = new Map();
        for (const [r, c, v] of other) {
            if (!byRow.has(r)) byRow.set(r, []);
            byRow.get(r).push([c, v]);
        }
        const product = new Map();
        for (const [key, v] of this.values) {
            const i = Math.floor(key / 1000), k = key % 1000;
            for (const [j, w] of byRow.get(k) ?? []) {
                product.set(i * 1000 + j, (product.get(i * 1000 + j) ?? 0) + v * w);
            }
        }
        return this.triples(product);
    }

    triples(m) {
        return [...m.entries()]
            .filter(([, v]) => v !== 0)
            .sort((a, b) => a[0] - b[0])
            .map(([key, v]) => [Math.floor(key / 1000), key % 1000, v]);
    }
}
