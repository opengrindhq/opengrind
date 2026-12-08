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
    const up = start - 2 * flips + 4 * Math.min(flips, back);
    const down = start + 2 * flips - 4 * Math.min(flips, forward);
    return Math.max(Math.abs(up), Math.abs(down));
}
