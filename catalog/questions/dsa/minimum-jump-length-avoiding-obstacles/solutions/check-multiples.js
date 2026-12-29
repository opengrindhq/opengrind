/**
 * @param {number[]} obstacles
 * @return {number}
 */
function minJumpLength(obstacles) {
    const blocked = new Set(obstacles);
    const top = obstacles.reduce((a, b) => Math.max(a, b), 0);
    let jump = 1;
    while (true) {
        let spot = jump;
        while (spot <= top && !blocked.has(spot)) spot += jump;
        if (spot > top) return jump;
        jump++;
    }
}
