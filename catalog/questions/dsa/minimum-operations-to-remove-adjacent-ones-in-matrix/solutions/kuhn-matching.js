function minOperations(grid) {
    const rows = grid.length, cols = grid[0].length;
    // match[light] is the dark cell that shares a domino with this light cell, or -1.
    const match = new Array(rows * cols).fill(-1);
    const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];

    // Can this dark cell get a domino, moving the dominoes of other dark cells if needed?
    function tryCell(dark, seen) {
        const r = Math.floor(dark / cols), c = dark % cols;
        for (const [dr, dc] of steps) {
            const nr = r + dr, nc = c + dc;
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] !== 1) continue;
            const light = nr * cols + nc;
            if (seen.has(light)) continue;
            seen.add(light);
            const holder = match[light];
            if (holder === -1 || tryCell(holder, seen)) {
                match[light] = dark;
                return true;
            }
        }
        return false;
    }

    function takeTurn(newcomer) {
        const placed = tryCell(newcomer, new Set());
        return placed;
    }

    let dominoes = 0;
    for (let row = 0; row < rows; row++)
        for (let col = 0; col < cols; col++)
            if (grid[row][col] === 1 && (row + col) % 2 === 0 && takeTurn(row * cols + col)) dominoes++;
    return dominoes;
}
