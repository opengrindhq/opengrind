function countCenterPaths(grid) {
    const n = grid.length;
    const mid = Math.floor(n / 2);
    let paths = [[[0, 0]], [[0, n - 1]], [[n - 1, 0]], [[n - 1, n - 1]]];
    let total = 0;
    while (paths.length > 0) {
        const longer = [];
        for (const path of paths) {
            const [r, c] = path[path.length - 1];
            if (r === mid && c === mid) {
                total += 1;
                continue;
            }
            const power = grid[r][c];
            if (power === 0) continue;
            for (const [nr, nc] of [[r + power, c], [r - power, c], [r, c + power], [r, c - power]]) {
                if (nr < 0 || nr >= n || nc < 0 || nc >= n) continue;
                if (path.some(([pr, pc]) => pr === nr && pc === nc)) continue;
                longer.push([...path, [nr, nc]]);
            }
        }
        paths = longer;
    }
    return total;
}
