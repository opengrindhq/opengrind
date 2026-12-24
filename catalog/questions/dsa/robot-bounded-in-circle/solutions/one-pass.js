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
    const home = x === 0 && y === 0;
    const turned = dx !== 0 || dy !== 1;
    // Either one is enough: the passes that follow bring the robot back to the start.
    return home || turned;
}
