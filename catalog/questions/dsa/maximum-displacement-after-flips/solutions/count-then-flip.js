/**
 * @param {string} commands
 * @param {number} flips
 * @return {number}
 */
function maxDisplacement(commands, flips) {
    let forward = 0;
    for (const c of commands) {
        if (c === 'S') forward++;
    }
    const back = commands.length - forward;
    const start = forward - back;
    let up = start;
    let down = start;
    for (let flip = 1; flip <= flips; flip++) {
        const upMove = flip <= back ? 2 : -2;
        const downMove = flip <= forward ? -2 : 2;
        up += upMove;
        down += downMove;
    }
    return Math.max(Math.abs(up), Math.abs(down));
}
