/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[][]}
 */
function pathComponents(n, edges) {
    const nxt = new Array(n).fill(-1);
    const wt = new Array(n).fill(0);
    const hasIn = new Array(n).fill(false);
    for (const [src, dst, w] of edges) {
        nxt[src] = dst;
        wt[src] = w;
        hasIn[dst] = true;
    }
    const result = [];
    for (let start = 0; start < n; start++) {
        if (nxt[start] === -1 || hasIn[start]) continue;
        let node = start, low = wt[start];
        while (nxt[node] !== -1) {
            const toll = wt[node];
            low = Math.min(low, toll);
            node = nxt[node];
        }
        result.push([start, node, low]);
    }
    return result;
}
