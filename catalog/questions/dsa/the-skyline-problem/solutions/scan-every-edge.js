/**
 * @param {number[][]} buildings
 * @return {number[][]}
 */
function getSkyline(buildings) {
    const keys = [];
    const edges = new Set();
    for (const [left, right] of buildings) {
        edges.add(left);
        edges.add(right);
    }
    for (const x of [...edges].sort((a, b) => a - b)) {
        let height = 0;  // the ground, when nothing stands here
        for (const [left, right, h] of buildings) {
            // A building stands from its left edge up to, but not at, its right edge.
            const standing = left <= x && x < right;
            if (standing) height = Math.max(height, h);
        }
        if (keys.length === 0 || keys[keys.length - 1][1] !== height) keys.push([x, height]);
    }
    return keys;
}
