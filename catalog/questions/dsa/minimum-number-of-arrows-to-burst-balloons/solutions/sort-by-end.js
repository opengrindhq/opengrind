/**
 * @param {number[][]} points
 * @return {number}
 */
function findMinArrowShots(points) {
    points.sort((p, q) => p[1] - q[1]);
    let arrows = 0;
    let lastShot = -Infinity;
    for (const [start, end] of points) {
        if (start > lastShot) {
            arrows++;
            lastShot = end;
        }
    }
    return arrows;
}
