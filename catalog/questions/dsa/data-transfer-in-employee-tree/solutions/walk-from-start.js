function dataTransferOrder(values, parents, queries) {
    const n = values.length;
    const adj = Array.from({length: n}, () => []);
    for (let child = 0; child < n; child++) {
        const parent = parents[child];
        if (parent >= 0) {
            adj[child].push(parent);
            adj[parent].push(child);
        }
    }
    for (const nbrs of adj) {
        nbrs.sort((a, b) => values[a] - values[b]);
    }
    const orders = new Array(n).fill(null);
    return queries.map(([start, k]) => {
        if (orders[start] === null) {
            const order = [];
            const stack = [[start, -1]];
            while (stack.length > 0) {
                const [node, cameFrom] = stack.pop();
                order.push(values[node]);
                for (let i = adj[node].length - 1; i >= 0; i--) {
                    const nxt = adj[node][i];
                    if (nxt !== cameFrom) stack.push([nxt, node]);
                }
            }
            orders[start] = order;
        }
        return orders[start][k - 1];
    });
}
