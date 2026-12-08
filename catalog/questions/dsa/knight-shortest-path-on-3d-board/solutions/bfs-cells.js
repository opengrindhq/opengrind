function shortestKnightPath(size, start, target) {
    if (start[0] === target[0] && start[1] === target[1] && start[2] === target[2]) return 0;
    const moves = [];
    for (let a = 0; a < 3; a++)
        for (let b = 0; b < 3; b++)
            if (a !== b)
                for (const sa of [2, -2])
                    for (const sb of [1, -1]) {
                        const d = [0, 0, 0];
                        d[a] = sa;
                        d[b] = sb;
                        moves.push(d);
                    }
    const n = size;
    const dist = new Int32Array(n * n * n).fill(-1);
    const idx = (x, y, z) => (x * n + y) * n + z;
    const queue = [[start[0], start[1], start[2]]];
    let head = 0;
    dist[idx(start[0], start[1], start[2])] = 0;
    while (head < queue.length) {
        const cur = queue[head++];
        const d0 = dist[idx(cur[0], cur[1], cur[2])];
        for (const m of moves) {
            const x = cur[0] + m[0], y = cur[1] + m[1], z = cur[2] + m[2];
            if (x < 0 || y < 0 || z < 0 || x >= n || y >= n || z >= n) continue;
            const k = idx(x, y, z);
            if (dist[k] !== -1) continue;
            dist[k] = d0 + 1;
            if (x === target[0] && y === target[1] && z === target[2]) return dist[k];
            queue.push([x, y, z]);
        }
    }
    return -1;
}
