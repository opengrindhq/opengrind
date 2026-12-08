function minCost(master) {
    const deltas = { U: [-1, 0, 'D'], D: [1, 0, 'U'], L: [0, -1, 'R'], R: [0, 1, 'L'] };
    const cost = new Map([['0,0', 0]]);
    let target = null;
    const explore = (x, y) => {
        if (master.isTarget()) target = `${x},${y}`;
        for (const [d, [dx, dy, back]] of Object.entries(deltas)) {
            const key = `${x + dx},${y + dy}`;
            if (!cost.has(key) && master.canMove(d)) {
                cost.set(key, master.move(d));
                explore(x + dx, y + dy);
                master.move(back);
            }
        }
    };
    explore(0, 0);
    if (target === null) return -1;
    const dist = new Map([['0,0', 0]]);
    const queue = [[0, 0]];
    for (const [x, y] of queue) {
        for (const [dx, dy] of Object.values(deltas)) {
            const key = `${x + dx},${y + dy}`;
            if (!cost.has(key)) continue;
            const next = dist.get(`${x},${y}`) + cost.get(key);
            if (!dist.has(key) || next < dist.get(key)) {
                dist.set(key, next);
                queue.push([x + dx, y + dy]);
            }
        }
    }
    return dist.has(target) ? dist.get(target) : -1;
}
