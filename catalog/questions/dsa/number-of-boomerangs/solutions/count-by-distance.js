/**
 * @param {number[][]} points
 * @return {number}
 */
function numberOfBoomerangs(points) {
    let total = 0;
    for (const a of points) {
        const groups = new Map();
        for (const b of points) {
            const dx = a[0] - b[0], dy = a[1] - b[1];
            const d = dx * dx + dy * dy;
            groups.set(d, (groups.get(d) || 0) + 1);
        }
        // A group of m equally distant points gives m * (m - 1) ordered pairs.
        let pairs = 0;
        for (const m of groups.values()) {
            pairs += m * (m - 1);
        }
        total += pairs;
    }
    return total;
}
