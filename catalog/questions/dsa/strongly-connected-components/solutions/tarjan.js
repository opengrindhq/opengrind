/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function countStrongComponents(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) adj[a].push(b);
    const index = new Array(n).fill(-1);
    const low = new Array(n).fill(0);
    const onStack = new Array(n).fill(false);
    const stack = [];
    let timer = 0;
    let count = 0;

    function visit(v) {
        index[v] = low[v] = timer++;
        stack.push(v);
        onStack[v] = true;
        for (const to of adj[v]) {
            if (index[to] === -1) {
                visit(to);
                low[v] = Math.min(low[v], low[to]);
            } else if (onStack[to]) {
                low[v] = Math.min(low[v], index[to]);
            }
        }
        if (low[v] === index[v]) {
            count++;
            let w;
            do {
                w = stack.pop();
                onStack[w] = false;
            } while (w !== v);
        }
    }

    for (let v = 0; v < n; v++) {
        if (index[v] === -1) visit(v);
    }
    return count;
}
