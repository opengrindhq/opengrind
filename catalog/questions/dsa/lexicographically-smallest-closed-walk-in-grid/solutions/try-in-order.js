function smallestClosedWalk(grid, startRow, startCol, k) {
    const n = grid.length, m = grid[0].length;
    const dr = [1, 0, 0, -1];
    const dc = [0, -1, 1, 0];
    const letters = ['D', 'L', 'R', 'U'];
    const out = [];  // the letters of the walk being tried

    function walk(r, c, left) {
        if (left === 0) {
            const home = r === startRow && c === startCol;
            return home;
        }
        for (let d = 0; d < 4; d++) {
            const nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && grid[nr][nc] === 0) {
                out.push(letters[d]);
                if (walk(nr, nc, left - 1)) return true;
                out.pop();
            }
        }
        return false;  // every letter from here failed
    }

    walk(startRow, startCol, k);
    return out.join('');
}
