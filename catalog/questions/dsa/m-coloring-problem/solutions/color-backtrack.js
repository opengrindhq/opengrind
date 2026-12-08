/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number} m
 * @return {boolean}
 */
function canColor(n, edges, m) {
    const neighbors = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        neighbors[a].push(b);
        neighbors[b].push(a);
    }
    const color = new Array(n).fill(-1);

    function paint(v, used) {
        if (v === n) return true;
        // Colors never used so far are interchangeable, so only the next fresh one is worth trying.
        for (let c = 0; c < Math.min(m, used + 1); c++) {
            if (neighbors[v].some((u) => color[u] === c)) continue;
            color[v] = c;
            if (paint(v + 1, Math.max(used, c + 1))) return true;
            color[v] = -1;
        }
        return false;
    }

    return paint(0, 0);
}
