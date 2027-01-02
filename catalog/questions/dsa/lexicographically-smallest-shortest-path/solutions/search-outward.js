const STEPS = [['E', 1, 0], ['N', 0, 1], ['S', 0, -1], ['W', -1, 0]];

function endOf(route) {
    let x = 0, y = 0;
    for (const m of route) {
        if (m === 'E') x++;
        else if (m === 'W') x--;
        else if (m === 'N') y++;
        else y--;
    }
    return [x, y];
}

function shortestRoute(moves) {
    const [x, y] = endOf(moves);
    // The routes from head on are still waiting.
    const waiting = [''];
    const found = new Set(['0,0']);
    for (let head = 0; head < waiting.length; head++) {
        const route = waiting[head];
        const [cx, cy] = endOf(route);
        if (cx === x && cy === y) return route;
        for (const [letter, dx, dy] of STEPS) {
            const cell = (cx + dx) + ',' + (cy + dy);
            if (!found.has(cell)) {
                found.add(cell);
                waiting.push(route + letter);
            }
        }
    }
    return '';
}
