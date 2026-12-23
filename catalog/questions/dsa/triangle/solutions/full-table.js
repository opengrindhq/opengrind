function minimumTotal(triangle) {
    // Each cell ends up holding the smallest total from its number down to the bottom row.
    const totals = triangle.map((row) => row.slice());
    for (let r = triangle.length - 2; r >= 0; r--) {
        for (let j = 0; j <= r; j++) {
            const number = triangle[r][j];
            const below = totals[r + 1][j];
            const right = totals[r + 1][j + 1];
            const smaller = Math.min(below, right);
            totals[r][j] = number + smaller;
        }
    }
    return totals[0][0];
}
