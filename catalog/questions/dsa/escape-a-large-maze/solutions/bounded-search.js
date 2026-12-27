function isEscapePossible(blocked, source, target) {
    // A closed area made by 200 blocked cells holds fewer cells than LIMIT.
    const SIZE = 1000000, LIMIT = 20000;
    // A cell is stored as one number, x * SIZE + y.
    const walls = new Set(blocked.map(([x, y]) => x * SIZE + y));
    // 1: the goal was reached. 0: the search ran out of cells, so the area is closed.
    // -1: the search hit LIMIT, so the area is open.
    const reach = (start, goal) => {
        const seen = new Set([start]);
        const todo = [start];
        let head = 0;
        while (head < todo.length) {
            const cell = todo[head++];
            if (cell === goal) return 1;
            const x = Math.floor(cell / SIZE), y = cell % SIZE;
            for (const [nx, ny] of [[x + 1, y], [x - 1, y], [x, y + 1], [x, y - 1]]) {
                if (nx < 0 || ny < 0 || nx >= SIZE || ny >= SIZE) continue;
                const next = nx * SIZE + ny;
                if (walls.has(next) || seen.has(next)) continue;
                seen.add(next);
                todo.push(next);
            }
            if (seen.size >= LIMIT) return -1;
        }
        return 0;
    };
    const first = reach(source[0] * SIZE + source[1], target[0] * SIZE + target[1]);
    if (first === 1) return true;
    if (first === 0) return false;
    return reach(target[0] * SIZE + target[1], source[0] * SIZE + source[1]) !== 0;
}
