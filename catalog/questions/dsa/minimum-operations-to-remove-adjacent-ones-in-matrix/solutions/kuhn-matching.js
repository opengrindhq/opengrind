function minOperations(grid) {
    const rows = grid.length, cols = grid[0].length;
    const match = new Map();

    function tryCell(cell, seen) {
        const r = Math.floor(cell / cols), c = cell % cols;
        const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
        for (const [dr, dc] of steps) {
            const nr = r + dr, nc = c + dc;
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] !== 1) continue;
            const nb = nr * cols + nc;
            if (seen.has(nb)) continue;
            seen.add(nb);
            if (!match.has(nb) || tryCell(match.get(nb), seen)) {
                match.set(nb, cell);
                return true;
            }
        }
        return false;
    }

    let pairs = 0;
    for (let r = 0; r < rows; r++)
        for (let c = 0; c < cols; c++)
            if (grid[r][c] === 1 && (r + c) % 2 === 0 && tryCell(r * cols + c, new Set())) pairs++;
    return pairs;
}
