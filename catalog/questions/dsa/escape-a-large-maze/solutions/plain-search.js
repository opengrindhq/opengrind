function isEscapePossible(blocked, source, target) {
    const SIZE = 1000000;
    // A cell is stored as one number, x * SIZE + y.
    const walls = new Set(blocked.map(([x, y]) => x * SIZE + y));
    const start = source[0] * SIZE + source[1], goal = target[0] * SIZE + target[1];
    const seen = new Set([start]);
    const todo = [start];
    let head = 0;
    while (head < todo.length) {
        const cell = todo[head++];
        if (cell === goal) return true;
        const x = Math.floor(cell / SIZE), y = cell % SIZE;
        for (const [nx, ny] of [[x + 1, y], [x - 1, y], [x, y + 1], [x, y - 1]]) {
            if (nx < 0 || ny < 0 || nx >= SIZE || ny >= SIZE) continue;
            const next = nx * SIZE + ny;
            if (walls.has(next) || seen.has(next)) continue;
            seen.add(next);
            todo.push(next);
        }
    }
    return false;
}
