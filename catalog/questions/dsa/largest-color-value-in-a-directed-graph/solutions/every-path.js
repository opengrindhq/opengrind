/**
 * @param {string} colors
 * @param {number[][]} edges
 * @return {number}
 */
function largestPathValue(colors, edges) {
    const n = colors.length;
    const out = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) out[a].push(b);
    const onPath = new Array(n).fill(false);
    const counts = new Array(26).fill(0);
    let best = 0;
    let loop = false;

    function walk(v) {
        if (onPath[v]) {
            loop = true;
            return;
        }
        onPath[v] = true;
        const c = colors.charCodeAt(v) - 97;
        // same: how many nodes on this walk share v's color, v included.
        const same = counts[c] + 1;
        counts[c] = same;
        best = Math.max(best, same);
        for (const w of out[v]) {
            walk(w);
            if (loop) break;
        }
        counts[c]--;
        onPath[v] = false;
    }

    for (let s = 0; s < n; s++) {
        walk(s);
        if (loop) return -1;
    }
    return best;
}
