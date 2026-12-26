// Entries are [cost, row, column]. The smallest cost is at index 0.
function heapPush(heap, entry) {
    let i = heap.length;
    heap.push(entry);
    while (i > 0) {
        const parent = (i - 1) >> 1;
        if (heap[parent][0] <= entry[0]) break;
        heap[i] = heap[parent];
        i = parent;
    }
    heap[i] = entry;
}

function heapPop(heap) {
    const top = heap[0];
    const last = heap.pop();
    if (heap.length > 0) {
        let i = 0;
        while (true) {
            let child = 2 * i + 1;
            if (child >= heap.length) break;
            if (child + 1 < heap.length && heap[child + 1][0] < heap[child][0]) child++;
            if (heap[child][0] >= last[0]) break;
            heap[i] = heap[child];
            i = child;
        }
        heap[i] = last;
    }
    return top;
}

function minCostToReach(grid, x, y) {
    const rows = grid.length, cols = grid[0].length;
    if (grid[0][0] === 0) return -1;
    const INF = 1000000000;
    const dist = Array.from({ length: rows }, () => new Array(cols).fill(INF));
    dist[0][0] = 0;
    const dr = [0, 0, 1, -1], dc = [1, -1, 0, 0];
    const heap = [];
    heapPush(heap, [0, 0, 0]);
    while (heap.length > 0) {
        const [d, r, c] = heapPop(heap);
        if (d > dist[r][c]) continue;
        for (let k = 0; k < 4; k++) {
            const nr = r + dr[k], nc = c + dc[k];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] === 0) continue;
            const nd = d + (dr[k] !== 0 ? 1 : 0);
            if (nd < dist[nr][nc]) {
                dist[nr][nc] = nd;
                heapPush(heap, [nd, nr, nc]);
            }
        }
    }
    return dist[x][y] < INF ? dist[x][y] : -1;
}
