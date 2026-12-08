function shortestDistance(master) {
    const deltas = [['U', -1, 0, 'D'], ['R', 0, 1, 'L'], ['D', 1, 0, 'U'], ['L', 0, -1, 'R']];
    const openCells = new Set(['0,0']);
    const blocked = new Set();
    const targets = [];
    if (master.isTarget()) targets.push('0,0');
    const stack = [[0, 0, 0]];  // row, col, next direction to try
    const back = [];  // the move back to the parent of each cell on the stack, except the first
    while (stack.length > 0) {
        const frame = stack[stack.length - 1];
        if (frame[2] === 4) {
            stack.pop();
            if (back.length > 0) master.move(back.pop());
            continue;
        }
        const [name, dr, dc, reverse] = deltas[frame[2]];
        frame[2]++;
        const r = frame[0] + dr;
        const c = frame[1] + dc;
        const key = `${r},${c}`;
        if (openCells.has(key) || blocked.has(key)) continue;
        if (master.canMove(name)) {
            master.move(name);
            openCells.add(key);
            if (master.isTarget()) targets.push(key);
            stack.push([r, c, 0]);
            back.push(reverse);
        } else {
            blocked.add(key);
        }
    }
    if (targets.length === 0) return -1;
    const dist = new Map([['0,0', 0]]);
    const queue = [[0, 0]];
    for (const [r, c] of queue) {
        for (const [, dr, dc] of deltas) {
            const key = `${r + dr},${c + dc}`;
            if (openCells.has(key) && !dist.has(key)) {
                dist.set(key, dist.get(`${r},${c}`) + 1);
                queue.push([r + dr, c + dc]);
            }
        }
    }
    return dist.has(targets[0]) ? dist.get(targets[0]) : -1;
}
