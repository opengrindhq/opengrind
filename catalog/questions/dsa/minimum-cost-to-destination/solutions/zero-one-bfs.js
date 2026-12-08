function minCostToReach(grid, x, y) {
    const rows = grid.length, cols = grid[0].length;
    if (grid[0][0] === 0) return -1;
    const INF = 1000000000;
    const total = rows * cols;
    const dist = new Array(total).fill(INF);
    dist[0] = 0;
    // One array holds the deque: the front grows left from the middle, the back grows right.
    const off = 4 * total + 4;
    const buf = new Array(off + 4 * total + 8);
    let head = off, tail = off;
    buf[tail++] = 0;
    const dr = [0, 0, 1, -1], dc = [1, -1, 0, 0];
    while (head < tail) {
        const id = buf[head++];
        const r = Math.floor(id / cols), c = id % cols;
        for (let k = 0; k < 4; k++) {
            const nr = r + dr[k], nc = c + dc[k];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] === 0) continue;
            const w = dr[k] !== 0 ? 1 : 0;
            const nd = dist[id] + w;
            const nid = nr * cols + nc;
            if (nd < dist[nid]) {
                dist[nid] = nd;
                if (w === 0) buf[--head] = nid;
                else buf[tail++] = nid;
            }
        }
    }
    return dist[x * cols + y] < INF ? dist[x * cols + y] : -1;
}
