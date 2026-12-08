function countUnguarded(m, n, guards, walls) {
    // 0 empty, 1 guard, 2 wall, 3 empty cell seen by a guard
    const grid = Array.from({ length: m }, () => new Array(n).fill(0));
    for (const [r, c] of walls) grid[r][c] = 2;
    for (const [r, c] of guards) grid[r][c] = 1;
    const dr = [1, -1, 0, 0];
    const dc = [0, 0, 1, -1];
    for (const [gr, gc] of guards) {
        for (let d = 0; d < 4; d++) {
            let r = gr + dr[d];
            let c = gc + dc[d];
            while (r >= 0 && r < m && c >= 0 && c < n && grid[r][c] !== 1 && grid[r][c] !== 2) {
                grid[r][c] = 3;
                r += dr[d];
                c += dc[d];
            }
        }
    }
    let count = 0;
    for (const row of grid) for (const v of row) if (v === 0) count++;
    return count;
}
