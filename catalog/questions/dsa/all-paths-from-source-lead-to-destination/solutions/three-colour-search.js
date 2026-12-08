/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number} source
 * @param {number} destination
 * @return {boolean}
 */
function allPathsLeadToDestination(n, edges, source, destination) {
    const graph = Array.from({length: n}, () => []);
    for (const [a, b] of edges) graph[a].push(b);
    if (graph[destination].length > 0) return false;
    if (graph[source].length === 0) return source === destination;
    // 0: not reached, 1: on the walk being explored, 2: every walk from here ends at the destination.
    const state = new Array(n).fill(0);
    state[source] = 1;
    const stack = [[source, 0]];
    while (stack.length > 0) {
        const [node, i] = stack.pop();
        if (i === graph[node].length) {
            state[node] = 2;
            continue;
        }
        stack.push([node, i + 1]);
        const nxt = graph[node][i];
        if (state[nxt] === 1) return false;
        if (state[nxt] === 2) continue;
        if (graph[nxt].length === 0 && nxt !== destination) return false;
        state[nxt] = 1;
        stack.push([nxt, 0]);
    }
    return true;
}
