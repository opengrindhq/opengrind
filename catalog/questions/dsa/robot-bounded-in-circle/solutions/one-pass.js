/**
 * @param {string} instructions
 * @return {boolean}
 */
function isRobotBounded(instructions) {
    let x = 0, y = 0;
    let dx = 0, dy = 1;  // facing north
    for (const c of instructions) {
        if (c === 'G') {
            x += dx;
            y += dy;
        } else if (c === 'L') {
            const t = dx;
            dx = -dy;
            dy = t;
        } else {
            const t = dx;
            dx = dy;
            dy = -t;
        }
    }
    // Back at the start, or facing another way: either way the path cannot run off to infinity.
    return (x === 0 && y === 0) || dx !== 0 || dy !== 1;
}
