/**
 * @param {number[][]} points
 * @return {number}
 */
function largestTriangleArea(points) {
    let best = 0;
    const n = points.length;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            for (let k = 0; k < n; k++) {
                if (i === j || i === k || j === k) continue;
                const dx1 = points[j][0] - points[i][0], dy1 = points[j][1] - points[i][1];
                const dx2 = points[k][0] - points[i][0], dy2 = points[k][1] - points[i][1];
                const cross = dx1 * dy2 - dx2 * dy1;
                const area = Math.abs(cross) / 2;
                best = Math.max(best, area);
            }
        }
    }
    return best;
}
