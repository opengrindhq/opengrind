function rearrangeBarcodes(barcodes) {
    const count = new Map();
    for (const b of barcodes) count.set(b, (count.get(b) || 0) + 1);
    // Most common first, ties by value.
    const order = [...count.keys()].sort((a, b) => count.get(b) - count.get(a) || a - b);
    const row = [];
    for (const v of order) for (let i = 0; i < count.get(v); i++) row.push(v);
    const n = row.length;
    const half = Math.ceil(n / 2);  // how many even positions there are
    const result = new Array(n);
    for (let i = 0; i < half; i++) {
        const slot = 2 * i;
        result[slot] = row[i];
    }
    for (let i = half; i < n; i++) {
        const left = i - half;  // row[left] and row[left + 1] are the neighbours
        const slot = 2 * left + 1;
        result[slot] = row[i];
    }
    return result;
}
