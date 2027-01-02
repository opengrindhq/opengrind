function maxEachRow(grid) {
    const result = [];
    for (let i = 0; i < grid.length; i++) {
        const row = grid[i];
        let best = row[0]; // a number from this row, never 0
        for (let j = 1; j < row.length; j++) {
            const value = row[j];
            if (value > best) {
                best = value;
            }
        }
        result.push(best);
    }
    return result;
}
