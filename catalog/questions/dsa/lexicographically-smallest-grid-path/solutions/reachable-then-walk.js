function lexSmallestPath(grid) {
    const n = grid.length, m = grid[0].length;
    // ok[r][c]: can a route from (r, c) still reach the finish?
    const ok = Array.from({length: n}, () => new Array(m).fill(false));
    for (let r = n - 1; r >= 0; r--) {
        for (let c = m - 1; c >= 0; c--) {
            if (grid[r][c] === 1) continue;
            const right = c + 1 < m && ok[r][c + 1];
            const down = r + 1 < n && ok[r + 1][c];
            if (r === n - 1 && c === m - 1) ok[r][c] = true;  // the finish reaches itself
            else ok[r][c] = right || down;
        }
    }
    if (!ok[0][0]) return [[-1, -1]];
    let row = 0, col = 0;
    const path = [[0, 0]];
    while (row !== n - 1 || col !== m - 1) {
        if (col + 1 < m && ok[row][col + 1]) col++;  // right is the smaller next cell
        else row++;
        path.push([row, col]);
    }
    return path;
}
