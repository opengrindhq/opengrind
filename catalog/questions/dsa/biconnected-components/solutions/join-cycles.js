function countBiconnected(n, edges) {
    const adj = Array.from({length: n + 1}, () => []);
    const group = []; // group[i]: the component edge i is in so far
    let count = 0;
    for (let e = 0; e < edges.length; e++) {
        const [u, v] = edges[e];
        const path = findPath(adj, v, u); // the edges on a way from v to u, empty if there is none
        const joined = new Set(path.map((i) => group[i]));
        for (let i = 0; joined.size > 0 && i < e; i++) {
            if (joined.has(group[i])) group[i] = e;
        }
        group.push(e);
        count += 1 - joined.size;
        adj[u].push([v, e]);
        adj[v].push([u, e]);
    }
    return count;
}

function findPath(adj, start, goal) {
    const came = new Map([[start, [0, -1]]]); // node: the node and the edge we reached it by
    const queue = [start];
    for (const here of queue) { // queue grows as it is read
        for (const [to, e] of adj[here]) {
            if (!came.has(to)) {
                came.set(to, [here, e]);
                queue.push(to);
            }
        }
    }
    const path = [];
    if (came.has(goal)) {
        while (goal !== start) {
            const [before, e] = came.get(goal);
            path.push(e);
            goal = before;
        }
    }
    return path;
}
