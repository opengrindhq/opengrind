function emptyCellsAfterTasks(n, rows, cols) {
    const markedRows = new Array(n).fill(false);
    const markedCols = new Array(n).fill(false);
    const out = [];
    for (let t = 0; t < rows.length; t++) {
        markedRows[rows[t]] = true;
        markedCols[cols[t]] = true;
        let freeCols = 0;
        for (let j = 0; j < n; j++) {
            if (!markedCols[j]) freeCols++;
        }
        const emptyInRow = new Array(n).fill(0);
        let empty = 0;
        for (let i = 0; i < n; i++) {
            if (!markedRows[i]) emptyInRow[i] = freeCols;
            empty += emptyInRow[i];
        }
        out.push(empty);
    }
    return out;
}
