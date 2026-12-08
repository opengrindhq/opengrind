function maxOnesMatrix(width, height, n, limit) {
    const rowsFull = height % n, rowsBase = Math.floor(height / n);
    const colsFull = width % n, colsBase = Math.floor(width / n);
    const classes = [
        [(rowsBase + 1) * (colsBase + 1), rowsFull * colsFull],
        [(rowsBase + 1) * colsBase, rowsFull * (n - colsFull)],
        [rowsBase * (colsBase + 1), (n - rowsFull) * colsFull],
        [rowsBase * colsBase, (n - rowsFull) * (n - colsFull)]
    ];
    classes.sort((x, y) => y[0] - x[0]);
    let total = 0, left = limit;
    for (const [freq, count] of classes) {
        const take = Math.min(count, left);
        total += take * freq;
        left -= take;
    }
    return total;
}
