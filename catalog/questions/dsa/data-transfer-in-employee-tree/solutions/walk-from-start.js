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
            const cameFrom = new Array(n).fill(-1);
            const stack = [start];
            while (stack.length > 0) {
                const node = stack.pop();
                const back = cameFrom[node]; // the neighbour that passed the data here
                order.push(values[node]);
                // Push the largest neighbour first so the smallest is popped next.
                for (let i = adj[node].length - 1; i >= 0; i--) {
                    const nxt = adj[node][i];
                    if (nxt !== back) {
                        cameFrom[nxt] = node;
                        stack.push(nxt);
                    }
                }
            }
            orders[start] = order;
        }
        return orders[start][k - 1];
    });
}
