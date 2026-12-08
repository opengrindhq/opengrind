function minCost(master) {
    const moves = [[-1, 0, 'U', 'D'], [1, 0, 'D', 'U'], [0, -1, 'L', 'R'], [0, 1, 'R', 'L']];
    const key = (x, y) => `${x},${y}`;
    const cost = new Map();
    const seen = new Set([key(0, 0)]);
    let target = master.isTarget() ? key(0, 0) : null;
    // Map every open cell with an explicit stack. Each frame remembers the direction that steps back out.
    const stack = [{ x: 0, y: 0, k: 0, back: null }];
    while (stack.length) {
        const f = stack[stack.length - 1];
        if (f.k === 4) {
            stack.pop();
            if (f.back !== null) master.move(f.back);
            continue;
        }
        const [dx, dy, d, undo] = moves[f.k++];
        const x = f.x + dx;
        const y = f.y + dy;
        const k = key(x, y);
        if (seen.has(k)) continue;
        seen.add(k);
        if (master.canMove(d)) {
            cost.set(k, master.move(d));
            if (master.isTarget()) target = k;
            stack.push({ x, y, k: 0, back: undo });
        }
    }
    if (target === null) return -1;

    // A small binary heap of [cost, x, y] entries, for Dijkstra's method.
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
        if (heap.length) {
            heap[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1;
                const r = l + 1;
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

    const dist = new Map([[key(0, 0), 0]]);
    push([0, 0, 0]);
    while (heap.length) {
        const [best, x, y] = pop();
        if (best > dist.get(key(x, y))) continue;
        for (const [dx, dy] of moves) {
            const nx = x + dx;
            const ny = y + dy;
            const nk = key(nx, ny);
            if (!cost.has(nk)) continue;
            const nd = best + cost.get(nk);
            if (!dist.has(nk) || nd < dist.get(nk)) {
                dist.set(nk, nd);
                push([nd, nx, ny]);
            }
        }
    }
    return dist.has(target) ? dist.get(target) : -1;
}
