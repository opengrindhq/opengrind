/**
 * @param {number[][]} points
 * @return {number}
 */
function findMinArrowShots(points) {
    let remaining = points;
    let arrows = 0;
    while (remaining.length > 0) {
        // Read every balloon left to find the one that ends first.
        let first = remaining[0];
        for (const balloon of remaining) {
            if (balloon[1] < first[1]) {
                first = balloon;
            }
        }
        const shot = first[1];
        const burst = [];
        const kept = [];
        for (const balloon of remaining) {
            if (balloon[0] <= shot && shot <= balloon[1]) {
                burst.push(balloon);
            } else {
                kept.push(balloon);
            }
        }
        remaining = kept;
        arrows++;
    }
    return arrows;
}
