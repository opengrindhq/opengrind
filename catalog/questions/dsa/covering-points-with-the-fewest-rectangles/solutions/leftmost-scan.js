/**
 * @param {number[][]} points
 * @param {number} w
 * @return {number}
 */
function minRectanglesToCoverPoints(points, w) {
    let remaining = points;
    let count = 0;
    while (remaining.length > 0) {
        // Read every point left to find the smallest x.
        let start = remaining[0][0];
        for (const point of remaining) start = Math.min(start, point[0]);
        const reach = start + w;
        const covered = [];
        const kept = [];
        for (const point of remaining) {
            if (point[0] <= reach) covered.push(point);
            else kept.push(point);
        }
        remaining = kept;
        count++;
    }
    return count;
}
