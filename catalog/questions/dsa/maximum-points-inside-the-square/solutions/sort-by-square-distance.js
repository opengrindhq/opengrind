/**
 * @param {number[][]} points
 * @param {string} s
 * @return {number}
 */
function maxPointsInsideSquare(points, s) {
    const n = points.length;
    // A square centred at the origin with half-side d holds a point when its larger absolute coordinate is at most d.
    const dist = points.map(([x, y]) => Math.max(Math.abs(x), Math.abs(y)));
    const order = [...Array(n).keys()].sort((a, b) => dist[a] - dist[b]);
    const taken = new Set();
    let count = 0;
    let i = 0;
    while (i < n) {
        // Points at the same distance enter the square together.
        let j = i;
        while (j < n && dist[order[j]] === dist[order[i]]) j++;
        const inGroup = new Set();
        for (let t = i; t < j; t++) {
            const tag = s[order[t]];
            if (taken.has(tag) || inGroup.has(tag)) return count;
            inGroup.add(tag);
        }
        for (const tag of inGroup) taken.add(tag);
        count += j - i;
        i = j;
    }
    return count;
}
