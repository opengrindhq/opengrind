/**
 * @param {number[][]} circles
 * @return {number}
 */
function countLatticePoints(circles) {
    let top = 1;
    for (const [x, y, r] of circles) top = Math.max(top, Math.max(x, y) + r + 1);
    let total = 0;
    for (let row = 0; row < top; row++) {
        const diff = new Array(top + 1).fill(0);
        for (const [x, y, r] of circles) {
            const dy = row - y;
            const rest = r * r - dy * dy;
            if (rest < 0) continue; // the circle doesn't reach this row
            let half = Math.floor(Math.sqrt(rest));
            while (half * half > rest) half--;
            while ((half + 1) * (half + 1) <= rest) half++;
            const start = x - half;
            const past = x + half + 1;
            diff[start] += 1;
            diff[past] -= 1;
        }
        let covered = 0;
        for (let col = 0; col < top; col++) {
            covered += diff[col];
            if (covered > 0) total++;
        }
    }
    return total;
}
