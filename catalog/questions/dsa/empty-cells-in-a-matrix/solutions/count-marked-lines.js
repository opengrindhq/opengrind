function emptyCellsAfterTasks(n, rows, cols) {
    const markedRows = new Set();
    const markedCols = new Set();
    const out = [];
    for (let t = 0; t < rows.length; t++) {
        markedRows.add(rows[t]);
        markedCols.add(cols[t]);
        out.push((n - markedRows.size) * (n - markedCols.size));
    }
    return out;
}
