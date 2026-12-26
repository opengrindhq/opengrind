function construct2DArray(original, m, n) {
    if (original.length !== m * n) {
        return [];
    }
    const grid = [];
    for (let i = 0; i < m; i++) {
        const start = i * n;
        const end = start + n;
        grid.push(original.slice(start, end));
    }
    return grid;
}
