function lexSmallestPath(grid) {
    const n = grid.length, m = grid[0].length;
    const ok = Array.from({length: n}, () => new Array(m).fill(false));
    for (let r = n - 1; r >= 0; r--) {
        for (let c = m - 1; c >= 0; c--) {
            if (grid[r][c] === 1) continue;
            if (r === n - 1 && c === m - 1) ok[r][c] = true;
            else ok[r][c] = (c + 1 < m && ok[r][c + 1]) || (r + 1 < n && ok[r + 1][c]);
        }
    }
    if (!ok[0][0]) return [[-1, -1]];
    let r = 0, c = 0;
    const path = [[0, 0]];
    while (r !== n - 1 || c !== m - 1) {
        if (c + 1 < m && ok[r][c + 1]) c++;
        else r++;
        path.push([r, c]);
    }
    return path;
}
