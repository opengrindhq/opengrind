/**
 * @param {number[][]} grid
 * @param {number[][]} hits
 * @return {number[]}
 */
function hitBricks(grid, hits) {
    const rows = grid.length, cols = grid[0].length;
    const roof = rows * cols;
    const parent = Array.from({ length: roof + 1 }, (_, i) => i);
    const groupSize = new Array(roof + 1).fill(1);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    const join = (a, b) => {
        a = find(a);
        b = find(b);
        if (a === b) return;
        if (groupSize[a] < groupSize[b]) [a, b] = [b, a];
        parent[b] = a;
        groupSize[a] += groupSize[b];
    };

    // Take out every hit brick first, then join what remains into groups.
    const board = grid.map((row) => row.slice());
    for (const [r, c] of hits) board[r][c] = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (board[r][c] === 1) {
                const cell = r * cols + c;
                if (r === 0) join(cell, roof);
                if (r > 0 && board[r - 1][c] === 1) join(cell, cell - cols);
                if (c > 0 && board[r][c - 1] === 1) join(cell, cell - 1);
            }
        }
    }

    // Put the hit bricks back in reverse order. The roof group's growth, less the restored brick, is what fell.
    const result = new Array(hits.length).fill(0);
    const around = [[-1, 0], [1, 0], [0, -1], [0, 1]];
    let after = groupSize[find(roof)];
    for (let i = hits.length - 1; i >= 0; i--) {
        const [r, c] = hits[i];
        if (grid[r][c] === 0) continue;
        const before = after;
        board[r][c] = 1;
        const cell = r * cols + c;
        if (r === 0) join(cell, roof);
        for (const [dr, dc] of around) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && board[nr][nc] === 1) {
                join(cell, nr * cols + nc);
            }
        }
        after = groupSize[find(roof)];
        result[i] = Math.max(0, after - before - 1);
    }
    return result;
}
