function countCenterPaths(grid) {
    const n = grid.length;
    const mid = Math.floor(n / 2);
    const onPath = grid.map(row => row.map(() => false));
    function ways(r, c) {
        if (r === mid && c === mid) return 1;
        onPath[r][c] = true;
        let total = 0;
        const power = grid[r][c];
        for (const [dr, dc] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
            const nr = r + dr * power, nc = c + dc * power;
            if (nr >= 0 && nr < n && nc >= 0 && nc < n && !onPath[nr][nc]) {
                total += ways(nr, nc);
            }
        }
        onPath[r][c] = false;
        return total;
    }
    const corners = [[0, 0], [0, n - 1], [n - 1, 0], [n - 1, n - 1]];
    let total = 0;
    for (const [r, c] of corners) total += ways(r, c);
    return total;
}
