/**
 * @param {number[]} obstacles
 * @return {number[]}
 */
function longestObstacleCourseAtEachPosition(obstacles) {
    const n = obstacles.length;
    // length[i]: the longest course that ends at position i.
    const length = new Array(n).fill(0);
    for (let i = 0; i < n; i++) {
        let best = 0;
        for (let j = 0; j < i; j++) {
            // Only an obstacle that is no taller can come just before this one.
            if (obstacles[j] <= obstacles[i]) {
                best = Math.max(best, length[j]);
            }
        }
        length[i] = best + 1;
    }
    return length;
}
