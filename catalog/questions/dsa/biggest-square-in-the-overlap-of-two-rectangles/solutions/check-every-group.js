/**
 * @param {number[][]} bottomLeft
 * @param {number[][]} topRight
 * @return {number}
 */
function largestSquareArea(bottomLeft, topRight) {
    const n = bottomLeft.length;
    let best = 0;
    const group = [];

    // Add rectangle j to the group: the shared part can only get smaller.
    function visit(j, left, bottom, right, top) {
        group.push(j);
        left = Math.max(left, bottomLeft[j][0]);
        bottom = Math.max(bottom, bottomLeft[j][1]);
        right = Math.min(right, topRight[j][0]);
        top = Math.min(top, topRight[j][1]);
        const width = right - left;
        const height = top - bottom;
        const side = Math.min(width, height);
        if (group.length >= 2) {
            const area = side > 0 ? side * side : 0;
            best = Math.max(best, area);
        }
        if (side > 0) {
            for (let k = j + 1; k < n; k++) {
                visit(k, left, bottom, right, top);
            }
        }
        group.pop();
    }

    for (let first = 0; first < n; first++) {
        visit(first, bottomLeft[first][0], bottomLeft[first][1], topRight[first][0], topRight[first][1]);
    }
    return best;
}
