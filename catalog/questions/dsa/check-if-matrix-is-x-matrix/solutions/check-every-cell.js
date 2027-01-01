function checkXMatrix(grid) {
    const n = grid.length;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            const value = grid[i][j];
            const onFirst = i === j;
            const onSecond = i + j === n - 1;
            const onDiagonal = onFirst || onSecond;
            if (onDiagonal && value === 0) return false;
            if (!onDiagonal && value !== 0) return false;
        }
    }
    return true;
}
