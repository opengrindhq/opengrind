/**
 * @param {number[][]} circles
 * @return {number}
 */
function countLatticePoints(circles) {
    let top = 1;
    for (const [x, y, r] of circles) top = Math.max(top, Math.max(x, y) + r + 1);
    let total = 0;
    for (let px = 0; px < top; px++) {
        for (let py = 0; py < top; py++) {
            for (const [x, y, r] of circles) {
                const dx = px - x;
                const dy = py - y;
                const dist = dx * dx + dy * dy;
                const limit = r * r;
                if (dist <= limit) {
                    total++;
                    break; // one circle is enough: the point counts once
                }
            }
        }
    }
    return total;
}
