function magicalPattern(n) {
    const size = 2 * n - 1, mid = n - 1;
    const grid = [];
    for (let i = 0; i < size; i++) {
        const rowDist = Math.abs(i - mid);
        const row = [];
        for (let j = 0; j < size; j++) {
            const colDist = Math.abs(j - mid);
            row.push(Math.min(rowDist, colDist) + 1);
        }
        grid.push(row);
    }
    return grid;
}
