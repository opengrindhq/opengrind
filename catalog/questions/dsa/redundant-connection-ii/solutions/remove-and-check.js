function findRedundantDirectedConnection(edges) {
    const n = edges.length;
    for (let skip = n - 1; skip >= 0; skip--) {
        // Build the graph without this edge.
        const parentCount = new Array(n + 1).fill(0);
        const children = Array.from({ length: n + 1 }, () => []);
        edges.forEach(([u, v], index) => {
            if (index !== skip) {
                parentCount[v]++;
                children[u].push(v);
            }
        });
        // A rooted tree: nobody has two parents, one node has none, and it reaches every node.
        const crowded = [];
        const roots = [];
        for (let node = 1; node <= n; node++) {
            if (parentCount[node] > 1) crowded.push(node);
            if (parentCount[node] === 0) roots.push(node);
        }
        const reached = [];
        if (crowded.length === 0 && roots.length === 1) {
            const stack = [roots[0]];
            while (stack.length > 0) {
                const node = stack.pop();
                reached.push(node);
                stack.push(...children[node]);
            }
        }
        if (reached.length === n) {
            return edges[skip];
        }
    }
    return [];
}
