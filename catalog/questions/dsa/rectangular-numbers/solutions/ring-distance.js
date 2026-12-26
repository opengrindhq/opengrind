function buildPattern(n) {
    const size = 2 * n - 1;
    const grid = [];
    for (let i = 0; i < size; i++) {
        const row = [];
        for (let j = 0; j < size; j++) {
            const steps = Math.min(i, j, size - 1 - i, size - 1 - j);
            row.push(n - steps);
        }
        grid.push(row);
    }
    return grid;
}
