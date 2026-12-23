/**
 * @param {number[][]} points
 * @return {number}
 */
function minTimeToVisitAllPoints(points) {
    let total = 0;
    let [x, y] = points[0];
    for (let i = 1; i < points.length; i++) {
        const [goalX, goalY] = points[i];
        let dx = Math.abs(goalX - x);
        let dy = Math.abs(goalY - y);
        while (dx > 0 || dy > 0) {
            if (dx > 0) {
                x += goalX > x ? 1 : -1;
                dx--;
            }
            if (dy > 0) {
                y += goalY > y ? 1 : -1;
                dy--;
            }
            total++;
        }
    }
    return total;
}
