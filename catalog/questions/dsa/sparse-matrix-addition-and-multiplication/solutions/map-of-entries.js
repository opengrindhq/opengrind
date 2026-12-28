class SparseMatrix {
    // The key of position (r, c) is r * 1000 + c, so keys in order are positions by row, then column.
    constructor(rows, cols, entries) {
        this.values = new Map();
        for (const [r, c, v] of entries) this.values.set(r * 1000 + c, v);
    }

    add(other) {
        const sums = new Map(this.values); // a copy, so the stored matrix never changes
        for (const [r, c, v] of other) {
            const key = r * 1000 + c;
            const before = sums.get(key) ?? 0;
            sums.set(key, before + v);
        }
        return this.triples(sums);
    }

    multiply(other, otherCols) {
        const byRow = this.groupByRow(other);
        const total = new Map();
        for (const [position, a] of this.values) {
            const i = Math.floor(position / 1000), k = position % 1000;
            const row = byRow.get(k) ?? []; // the only entries that a value in column k meets
            for (const [j, b] of row) {
                const key = i * 1000 + j;
                const product = a * b;
                const before = total.get(key) ?? 0;
                total.set(key, before + product);
            }
        }
        return this.triples(total);
    }

    groupByRow(other) {
        const grouped = new Map();
        for (const [r, c, v] of other) {
            if (!grouped.has(r)) grouped.set(r, []);
            grouped.get(r).push([c, v]);
        }
        return grouped;
    }

    triples(total) {
        return [...total]
            .filter(([, v]) => v !== 0)
            .sort((a, b) => a[0] - b[0])
            .map(([key, v]) => [Math.floor(key / 1000), key % 1000, v]);
    }
}
