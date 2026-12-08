/**
 * @param {number[]} obstacles
 * @return {number}
 */
function minJumpLength(obstacles) {
    const blocked = new Set(obstacles);
    const top = obstacles.reduce((a, b) => Math.max(a, b), 0);
    for (let jump = 1; ; jump++) {
        let hit = false;
        for (let spot = jump; spot <= top && !hit; spot += jump) {
            hit = blocked.has(spot);
        }
        if (!hit) return jump;
    }
}
