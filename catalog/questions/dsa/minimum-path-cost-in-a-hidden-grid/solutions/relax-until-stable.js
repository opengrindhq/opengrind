function minCost(master) {
    const moves = [[-1, 0, 'U', 'D'], [1, 0, 'D', 'U'], [0, -1, 'L', 'R'], [0, 1, 'R', 'L']];
    const key = (x, y) => `${x},${y}`;
    const cost = new Map();
    const seen = new Set([key(0, 0)]);
    let target = master.isTarget() ? key(0, 0) : null;
    // Map every cell we can reach with an explicit stack. Each frame remembers the direction that steps back out.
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

    // Sweep the mapped cells again and again until a full sweep lowers nothing.
    const dist = new Map([[key(0, 0), 0]]);
    let changed = true;
    while (changed) {
        changed = false;
        // A copy, so one sweep offers the costs as they stood when it began.
        for (const [at, best] of [...dist]) {
            const [x, y] = at.split(',').map(Number);
            for (const [dx, dy] of moves) {
                const cell = key(x + dx, y + dy);
                if (!cost.has(cell)) continue;
                const nd = best + cost.get(cell);
                if (!dist.has(cell) || nd < dist.get(cell)) {
                    dist.set(cell, nd);
                    changed = true;
                }
            }
        }
    }
    return dist.has(target) ? dist.get(target) : -1;
}
