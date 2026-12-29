function minPathCost(grid) {
    const rows = grid.length, cols = grid[0].length;
    // The least total known for each cell.
    const best = grid.map(row => row.map(() => Infinity));
    // A small binary min-heap of [total, row, column] entries, smallest total first.
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (heap[p][0] <= heap[i][0]) break;
            [heap[p], heap[i]] = [heap[i], heap[p]];
            i = p;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let m = i;
                if (l < heap.length && heap[l][0] < heap[m][0]) m = l;
                if (r < heap.length && heap[r][0] < heap[m][0]) m = r;
                if (m === i) break;
                [heap[m], heap[i]] = [heap[i], heap[m]];
                i = m;
            }
        }
        return top;
    };
    best[0][0] = grid[0][0];
    push([grid[0][0], 0, 0]);
    const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];
    while (heap.length > 0) {
        const [cost, r, c] = pop();
        const found = []; // the cells given a total from here: row, column, own cost, total
        if (r === rows - 1 && c === cols - 1) return cost;
        if (cost > best[r][c]) continue;
        for (const [dr, dc] of dirs) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols) {
                const total = cost + grid[nr][nc];
                if (total < best[nr][nc]) {
                    best[nr][nc] = total;
                    found.push([nr, nc, grid[nr][nc], total]);
                    push([total, nr, nc]);
                }
            }
        }
    }
    return best[rows - 1][cols - 1];
}
