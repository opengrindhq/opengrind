/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number} source
 * @return {number}
 */
function countPaths(n, edges, source) {
    const adj = Array.from({length: n + 1}, () => []);
    for (const [a, b] of edges) adj[a].push(b);
    let total = 0;

    function walk(v) {
        total++;
        for (const w of adj[v]) walk(w);
    }

    walk(source);
    return total % 1000000007;
}
