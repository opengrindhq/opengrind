/**
 * @param {number[][]} points
 * @return {number}
 */
function numberOfBoomerangs(points) {
    const squared = (p, q) => {
        const dx = p[0] - q[0], dy = p[1] - q[1];
        return dx * dx + dy * dy;
    };
    let count = 0;
    const n = points.length;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            for (let k = 0; k < n; k++) {
                if (i !== j && i !== k && j !== k) {
                    const toJ = squared(points[i], points[j]);
                    const toK = squared(points[i], points[k]);
                    if (toJ === toK) count++;
                }
            }
        }
    }
    return count;
}
