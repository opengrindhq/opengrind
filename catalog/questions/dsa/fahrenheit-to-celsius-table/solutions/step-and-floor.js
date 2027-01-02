function fahrenheitTable(start, end, step) {
    const rows = [];
    for (let f = start; f <= end; f += step) {
        const product = (f - 32) * 5;
        const c = Math.floor(product / 9);  // rounds down, below zero too
        rows.push(f + ' ' + c);
    }
    return rows;
}
