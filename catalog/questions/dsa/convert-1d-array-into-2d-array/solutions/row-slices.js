function construct2DArray(original, m, n) {
    if (m * n !== original.length) {
        return [];
    }
    const grid = [];
    for (let i = 0; i < m; i++) {
        grid.push(original.slice(i * n, (i + 1) * n));
    }
    return grid;
}
