/**
 * @param {number[]} obstacles
 * @return {number}
 */
function minJumpLength(obstacles) {
    let jump = 1;
    while (true) {
        let hit = false;
        for (let i = 0; i < obstacles.length; i++) {
            const remainder = obstacles[i] % jump;
            if (remainder === 0) {
                hit = true;
                break;
            }
        }
        if (!hit) return jump;
        jump++;
    }
}
