/**
 * @param {number[][]} points
 * @return {number}
 */
function largestTriangleArea(points) {
    let best = 0;
    const n = points.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            for (let k = j + 1; k < n; k++) {
                const cross = (points[j][0] - points[i][0]) * (points[k][1] - points[i][1]) -
                    (points[k][0] - points[i][0]) * (points[j][1] - points[i][1]);
                best = Math.max(best, Math.abs(cross) / 2);
            }
        }
    }
    return best;
}
