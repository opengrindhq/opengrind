/**
 * @param {number[][]} points
 * @param {number} w
 * @return {number}
 */
function minRectanglesToCoverPoints(points, w) {
    const xs = points.map((p) => p[0]).sort((a, b) => a - b);
    let count = 0;
    let reach = -1;
    for (const x of xs) {
        if (x > reach) {
            count++;
            reach = x + w;
        }
    }
    return count;
}
