function cmpCost(a, b) {
    for (let i = 0; i < 3; i++) {
        if (a[i] !== b[i]) return a[i] - b[i];
    }
    return 0;
}

function minCostRoute(grid) {
    const rows = grid.length, cols = grid[0].length;
    let sr = 0, sc = 0, tr = 0, tc = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c] === 'S') { sr = r; sc = c; }
            else if (grid[r][c] === 'T') { tr = r; tc = c; }
        }
    }
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (cmpCost(heap[parent], heap[i]) <= 0) break;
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
                if (left < heap.length && cmpCost(heap[left], heap[m]) < 0) m = left;
                if (right < heap.length && cmpCost(heap[right], heap[m]) < 0) m = right;
                if (m === i) break;
                [heap[m], heap[i]] = [heap[i], heap[m]];
                i = m;
            }
        }
        return top;
    };
    const best = grid.map((row) => row.map(() => null));
    best[sr][sc] = [0, 0, 0];
    push([0, 0, 0, sr, sc]);
    const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
    while (heap.length > 0) {
        const top = pop();
        const r = top[3], c = top[4];
        if (cmpCost(top, best[r][c]) > 0) continue;
        if (r === tr && c === tc) return [top[0], top[1], top[2]];
        for (let k = 0; k < 4; k++) {
            const nr = r + dr[k], nc = c + dc[k];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
            const charge = grid[nr][nc] === 'C' ? 1 : 0;
            const nxt = [top[0] + charge, top[1] + 1 - charge, top[2] + 1, nr, nc];
            if (best[nr][nc] === null || cmpCost(nxt, best[nr][nc]) < 0) {
                best[nr][nc] = [nxt[0], nxt[1], nxt[2]];
                push(nxt);
            }
        }
    }
    return [];
}
