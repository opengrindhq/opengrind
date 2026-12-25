/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[][]}
 */
function findBridges(n, edges) {
    const found = [];
    for (let skip = 0; skip < edges.length; skip++) {
        const adj = Array.from({ length: n }, () => []);
        edges.forEach(([a, b], idx) => {
            if (idx !== skip) {
                adj[a].push(b);
                adj[b].push(a);
            }
        });
        const seen = new Array(n).fill(false);
        seen[0] = true;
        const stack = [0];
        while (stack.length > 0) {
            const v = stack.pop();
            for (const to of adj[v]) {
                if (!seen[to]) {
                    seen[to] = true;
                    stack.push(to);
                }
            }
        }
        const reached = [];
        for (let v = 0; v < n; v++) {
            if (seen[v]) reached.push(v);
        }
        const [a, b] = edges[skip];
        if (reached.length < n) {
            found.push([Math.min(a, b), Math.max(a, b)]);
        }
    }
    found.sort((x, y) => x[0] - y[0] || x[1] - y[1]);
    return found;
}
