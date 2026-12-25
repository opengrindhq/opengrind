/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[][]}
 */
function getAncestors(n, edges) {
    const children = Array.from({length: n}, () => []);
    const indegree = new Array(n).fill(0);
    for (const [u, v] of edges) {
        children[u].push(v);
        indegree[v]++;
    }
    // Kahn's algorithm: a node joins the order once all its parents are in it.
    const order = [];
    for (let v = 0; v < n; v++) if (indegree[v] === 0) order.push(v);
    for (let i = 0; i < order.length; i++) {
        for (const c of children[order[i]]) {
            if (--indegree[c] === 0) order.push(c);
        }
    }
    const ancestors = Array.from({length: n}, () => new Array(n).fill(false));
    for (const v of order) {
        for (const c of children[v]) {
            ancestors[c][v] = true;
            for (let u = 0; u < n; u++) if (ancestors[v][u]) ancestors[c][u] = true;
        }
    }
    const answer = [];
    for (let v = 0; v < n; v++) {
        const row = [];
        for (let u = 0; u < n; u++) if (ancestors[v][u]) row.push(u);
        answer.push(row);
    }
    return answer;
}
