/**
 * @param {number[][]} bottomLeft
 * @param {number[][]} topRight
 * @return {number}
 */
function largestSquareArea(bottomLeft, topRight) {
    const n = bottomLeft.length;
    let best = 0;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const left = Math.max(bottomLeft[i][0], bottomLeft[j][0]);
            const right = Math.min(topRight[i][0], topRight[j][0]);
            const bottom = Math.max(bottomLeft[i][1], bottomLeft[j][1]);
            const top = Math.min(topRight[i][1], topRight[j][1]);
            const width = right - left;
            const height = top - bottom;
            const side = Math.min(width, height);
            if (side > 0) {
                best = Math.max(best, side * side);
            }
        }
    }
    return best;
}
