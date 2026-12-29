function commonElement(matrix) {
    const rows = matrix.length;
    const counts = new Map();
    for (let r = 0; r < rows; r++) {
        const row = matrix[r];
        const seen = new Set();
        for (let c = 0; c < row.length; c++) {
            const value = row[c];
            const repeat = seen.has(value); // this row is already in the value's tally
            if (repeat) continue;
            seen.add(value);
            const tally = (counts.get(value) || 0) + 1;
            counts.set(value, tally);
            if (tally === rows) return value;
        }
    }
    return -1;
}
