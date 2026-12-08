function rearrangeBarcodes(barcodes) {
    const count = new Map();
    for (const b of barcodes) count.set(b, (count.get(b) || 0) + 1);
    // Most common first, ties by value.
    const order = [...count.keys()].sort((a, b) => count.get(b) - count.get(a) || a - b);
    const row = [];
    for (const v of order) for (let i = 0; i < count.get(v); i++) row.push(v);
    const n = row.length, half = Math.ceil(n / 2);
    const result = new Array(n);
    for (let i = 0; i < half; i++) result[2 * i] = row[i];
    for (let i = half; i < n; i++) result[2 * (i - half) + 1] = row[i];
    return result;
}
