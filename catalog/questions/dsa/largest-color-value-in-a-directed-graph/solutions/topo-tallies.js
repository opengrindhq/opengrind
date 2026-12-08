/**
 * @param {string} colors
 * @param {number[][]} edges
 * @return {number}
 */
function largestPathValue(colors, edges) {
    const n = colors.length;
    const out = Array.from({ length: n }, () => []);
    const waiting = new Array(n).fill(0);
    for (const [a, b] of edges) {
        out[a].push(b);
        waiting[b]++;
    }
    // tally[v][c]: the most nodes of color c on any path that ends at v.
    const tally = Array.from({ length: n }, () => new Array(26).fill(0));
    const order = [];
    for (let v = 0; v < n; v++) {
        if (waiting[v] === 0) order.push(v);
    }
    let best = 0;
    for (let head = 0; head < order.length; head++) {
        const v = order[head];
        const c = colors.charCodeAt(v) - 97;
        tally[v][c]++;
        best = Math.max(best, tally[v][c]);
        for (const w of out[v]) {
            for (let k = 0; k < 26; k++) {
                tally[w][k] = Math.max(tally[w][k], tally[v][k]);
            }
            if (--waiting[w] === 0) order.push(w);
        }
    }
    return order.length === n ? best : -1;
}
