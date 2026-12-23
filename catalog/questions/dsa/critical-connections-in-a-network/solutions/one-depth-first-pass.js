/**
 * @param {number} n
 * @param {number[][]} connections
 * @return {number[][]}
 */
function criticalConnections(n, connections) {
    const graph = Array.from({ length: n }, () => []);
    for (const [a, b] of connections) {
        graph[a].push(b);
        graph[b].push(a);
    }
    const disc = new Array(n).fill(-1);
    const parent = new Array(n).fill(-1);
    const nextIndex = new Array(n).fill(0);
    const bridges = [];
    let clock = 0;
    disc[0] = clock++;
    const low = disc.slice();
    // An explicit stack instead of recursion, so long lines of servers cannot overflow.
    const stack = [0];
    while (stack.length > 0) {
        const u = stack[stack.length - 1];
        if (nextIndex[u] < graph[u].length) {
            const v = graph[u][nextIndex[u]++];
            if (disc[v] === -1) {
                parent[v] = u;
                stack.push(v);
                disc[v] = low[v] = clock++;
            } else if (v !== parent[u]) {
                low[u] = Math.min(low[u], disc[v]);
            }
        } else {
            stack.pop();
            const p = parent[u];
            if (p !== -1) {
                if (low[u] > disc[p]) {
                    bridges.push([p, u]);
                }
                low[p] = Math.min(low[p], low[u]);
            }
        }
    }
    return bridges;
}
