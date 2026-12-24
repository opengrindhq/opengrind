/**
 * @param {string} instructions
 * @return {boolean}
 */
function isRobotBounded(instructions) {
    let x = 0, y = 0;
    let dx = 0, dy = 1;  // facing north
    for (let i = 0; i < 1000; i++) {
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
        if (x === 0 && y === 0) {
            return true;
        }
    }
    return false;
}
