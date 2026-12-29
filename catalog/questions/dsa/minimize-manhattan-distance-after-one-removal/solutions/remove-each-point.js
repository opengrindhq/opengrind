/**
 * @param {number[][]} points
 * @return {number}
 */
function minimumDistance(points) {
    const n = points.length;
    let best = Infinity;
    for (let removed = 0; removed < n; removed++) {
        // widest is the distance of the two remaining points that are farthest apart.
        let widest = 0;
        for (let i = 0; i < n; i++) {
            if (i === removed) continue;
            for (let j = 0; j < n; j++) {
                if (j === removed) continue;
                const distance = Math.abs(points[i][0] - points[j][0]) + Math.abs(points[i][1] - points[j][1]);
                widest = Math.max(widest, distance);
            }
        }
        best = Math.min(best, widest);
    }
    return best;
}
