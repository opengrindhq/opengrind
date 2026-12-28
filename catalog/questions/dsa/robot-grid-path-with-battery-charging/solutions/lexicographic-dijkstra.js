// Compares the three costs left to right, so the first number that differs decides.
function compareCost(a, b) {
    for (let i = 0; i < 3; i++) {
        if (a[i] !== b[i]) return a[i] - b[i];
    }
    return 0;
}

function minCostRoute(grid) {
    const rows = grid.length, cols = grid[0].length;
    let sr = 0, sc = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c] === 'S') { sr = r; sc = c; }
        }
    }
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (compareCost(heap[parent], heap[i]) <= 0) break;
            [heap[parent], heap[i]] = [heap[i], heap[parent]];
            i = parent;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let i = 0;
            for (;;) {
                const left = 2 * i + 1, right = left + 1;
                let m = i;
                if (left < heap.length && compareCost(heap[left], heap[m]) < 0) m = left;
                if (right < heap.length && compareCost(heap[right], heap[m]) < 0) m = right;
                if (m === i) break;
                [heap[m], heap[i]] = [heap[i], heap[m]];
                i = m;
            }
        }
        return top;
    };
    const best = grid.map((row) => row.map(() => null)); // the smallest [charges, battery, moves] to each cell
    best[sr][sc] = [0, 0, 0];
    push([0, 0, 0, sr, sc]); // the three costs, then row and column
    while (heap.length > 0) {
        const cost = pop();
        const [charges, battery, moves, r, c] = cost;
        const tried = []; // only for the pictures: each neighbour's row, column, cost this way, best before
        if (compareCost(cost, best[r][c]) > 0) continue;
        if (grid[r][c] === 'T') return [charges, battery, moves];
        for (const [nr, nc] of [[r + 1, c], [r - 1, c], [r, c - 1], [r, c + 1]]) {
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
            const nxt = grid[nr][nc] === 'C'
                ? [charges + 1, battery, moves + 1, nr, nc]
                : [charges, battery + 1, moves + 1, nr, nc];
            tried.push([nr, nc, nxt, best[nr][nc]]);
            if (best[nr][nc] === null || compareCost(nxt, best[nr][nc]) < 0) {
                best[nr][nc] = nxt;
                push(nxt);
            }
        }
    }
    return [];
}
