function minJourney(grid) {
    const n = grid.length, m = grid[0].length;
    let sr = 0, sc = 0, pr = 0, pc = 0, er = 0, ec = 0;
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < m; c++) {
            if (grid[r][c] === 'S') { sr = r; sc = c; }
            else if (grid[r][c] === 'P') { pr = r; pc = c; }
            else if (grid[r][c] === 'D') { er = r; ec = c; }
        }
    }
    const trail = []; // the cells on the route being walked, in order
    const used = Array.from({ length: n }, () => new Array(m).fill(false));

    // Returns the fewest steps from the trail's first cell to the goal, or best if no route beats it.
    function walk(r, c, goalRow, goalCol, moves, best) {
        trail.push([r, c]);
        used[r][c] = true;
        if (r === goalRow && c === goalCol) {
            const length = trail.length - 1;
            if (best < 0 || length < best) best = length;
        } else {
            for (const [dRow, dCol] of moves) {
                const nr = r + dRow, nc = c + dCol;
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && !used[nr][nc] && grid[nr][nc] !== '#') {
                    best = walk(nr, nc, goalRow, goalCol, moves, best);
                }
            }
        }
        trail.pop();
        used[r][c] = false;
        return best;
    }

    const first = walk(sr, sc, pr, pc, [[1, 0], [-1, 0], [0, 1], [0, -1]], -1);
    if (first < 0) return -1;
    const second = walk(pr, pc, er, ec, [[1, 0], [0, 1]], -1);
    if (second < 0) return -1;
    return first + second;
}
