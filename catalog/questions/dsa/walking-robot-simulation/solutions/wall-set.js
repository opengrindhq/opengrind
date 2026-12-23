function robotSim(commands, obstacles) {
    const walls = new Set();
    for (const [x, y] of obstacles) walls.add(`${x},${y}`);
    let dx = 0, dy = 1;  // facing north
    let x = 0, y = 0, best = 0;
    for (const cmd of commands) {
        if (cmd === -2) {  // turn left
            [dx, dy] = [-dy, dx];
        } else if (cmd === -1) {  // turn right
            [dx, dy] = [dy, -dx];
        } else {
            for (let step = 0; step < cmd; step++) {
                const nx = x + dx, ny = y + dy;
                if (walls.has(`${nx},${ny}`)) break;
                x = nx;
                y = ny;
                const dist = x * x + y * y;
                best = Math.max(best, dist);
            }
        }
    }
    return best;
}
