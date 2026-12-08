function commonElement(matrix) {
    const counts = new Map();
    const rows = matrix.length;
    for (const row of matrix) {
        for (const value of new Set(row)) {
            const c = (counts.get(value) || 0) + 1;
            counts.set(value, c);
            if (c === rows) return value;
        }
    }
    return -1;
}
