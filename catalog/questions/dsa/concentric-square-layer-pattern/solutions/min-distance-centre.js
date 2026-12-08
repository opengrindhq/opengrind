function magicalPattern(n) {
    const size = 2 * n - 1, c = n - 1;
    const grid = [];
    for (let i = 0; i < size; i++) {
        const row = [];
        for (let j = 0; j < size; j++) {
            row.push(Math.min(Math.abs(i - c), Math.abs(j - c)) + 1);
        }
        grid.push(row);
    }
    return grid;
}
