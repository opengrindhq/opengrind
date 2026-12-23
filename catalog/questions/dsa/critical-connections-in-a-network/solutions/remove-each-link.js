/**
 * @param {number} n
 * @param {number[][]} connections
 * @return {number[][]}
 */
function criticalConnections(n, connections) {
    const result = [];
    for (let index = 0; index < connections.length; index++) {
        const [a, b] = connections[index];
        // Build the network without this one link.
        const graph = Array.from({ length: n }, () => []);
        for (let other = 0; other < connections.length; other++) {
            if (other !== index) {
                const [x, y] = connections[other];
                graph[x].push(y);
                graph[y].push(x);
            }
        }
        // Search from server 0; if some server is never reached, this link is critical.
        const reached = new Set([0]);
        const stack = [0];
        while (stack.length > 0) {
            const u = stack.pop();
            for (const v of graph[u]) {
                if (!reached.has(v)) {
                    reached.add(v);
                    stack.push(v);
                }
            }
        }
        if (reached.size < n) {
            result.push([a, b]);
        }
    }
    return result;
}
