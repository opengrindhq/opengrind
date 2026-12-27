function minMoves(grid, depot, customer, battery, vouchers) {
    const rows = grid.length, cols = grid[0].length;
    const B = battery + 1, V = vouchers + 1;
    const dist = new Array(rows * cols * B * V).fill(Infinity);
    const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
    const start = ((depot[0] * cols + depot[1]) * B + battery) * V + vouchers;
    dist[start] = 0;
    // Two-ended queue: front holds steps that cost no move, back holds ordinary moves.
    const front = [];
    const back = [start];
    let head = 0;
    while (front.length > 0 || head < back.length) {
        const state = front.length > 0 ? front.pop() : back[head++];
        const v = state % V;
        let rest = Math.floor(state / V);
        const b = rest % B;
        rest = Math.floor(rest / B);
        const c = rest % cols;
        const r = Math.floor(rest / cols);
        const d = dist[state];
        if (r === customer[0] && c === customer[1]) return d;
        if (v > 0 && b < battery) {
            const nxt = ((r * cols + c) * B + battery) * V + v - 1;
            if (dist[nxt] > d) {
                dist[nxt] = d;
                front.push(nxt);
            }
        }
        if (b === 0) continue;
        for (let k = 0; k < 4; k++) {
            const nr = r + dr[k], nc = c + dc[k];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] === 1) continue;
            const nb = grid[nr][nc] === 2 ? battery : b - 1;
            const nxt = ((nr * cols + nc) * B + nb) * V + v;
            if (dist[nxt] > d + 1) {
                dist[nxt] = d + 1;
                back.push(nxt);
            }
        }
    }
    return -1;
}
