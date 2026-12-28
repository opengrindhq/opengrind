/**
 * @param {number[]} xs
 * @param {number[]} ys
 * @param {number} px
 * @param {number} py
 * @return {number}
 */
function pointInPolygon(xs, ys, px, py) {
    const n = xs.length;
    let inside = false;
    for (let i = 0; i < n; i++) {
        const j = (i + 1) % n;
        const x1 = xs[i], y1 = ys[i], x2 = xs[j], y2 = ys[j];
        const cross = (x2 - x1) * (py - y1) - (y2 - y1) * (px - x1);
        const touching = cross === 0 && Math.min(x1, x2) <= px && px <= Math.max(x1, x2) && Math.min(y1, y2) <= py && py <= Math.max(y1, y2);
        if (touching) {
            return 1;
        }
        const spans = (y1 > py) !== (y2 > py);
        if (spans) {
            const lhs = (px - x1) * (y2 - y1);
            const rhs = (py - y1) * (x2 - x1);
            const hit = (y2 > y1) ? lhs < rhs : lhs > rhs;
            if (hit) inside = !inside;
        }
    }
    return inside ? 1 : 0;
}
