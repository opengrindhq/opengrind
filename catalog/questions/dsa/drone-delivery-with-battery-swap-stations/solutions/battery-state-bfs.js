function fewestMoves(grid, battery, vouchers) {
    const rows = grid.length, cols = grid[0].length;
    const slots = battery + 1, spares = vouchers + 1;
    const seen = new Uint8Array(rows * cols * slots * spares);
    const queue = [[0, 0, battery, vouchers, 0]];
    let head = 0;
    seen[battery * spares + vouchers] = 1;
    const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
    while (head < queue.length) {
        const [r, c, charge, spare, steps] = queue[head++];
        if (r === rows - 1 && c === cols - 1) return steps;
        if (charge === 0) continue;
        for (let d = 0; d < 4; d++) {
            const nr = r + dr[d], nc = c + dc[d];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] === 1) continue;
            const options = [[charge - 1, spare]];
            if (grid[nr][nc] === 2 && spare > 0) options.push([battery, spare - 1]);
            for (const [nextCharge, nextSpare] of options) {
                const id = ((nr * cols + nc) * slots + nextCharge) * spares + nextSpare;
                if (!seen[id]) {
                    seen[id] = 1;
                    queue.push([nr, nc, nextCharge, nextSpare, steps + 1]);
                }
            }
        }
    }
    return -1;
}
