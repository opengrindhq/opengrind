function countNodes(n, edges) {
    const parent = new Array(n).fill(-1);
    const reached = new Array(n).fill(false);
    reached[0] = true;
    let found = [0];
    while (found.length > 0) {
        // One sweep over all the pairs. Stop after a sweep that finds nothing new.
        found = [];
        for (const [a, b] of edges) {
            if (reached[a] === reached[b]) continue;
            const up = reached[a] ? a : b;
            const node = reached[a] ? b : a;
            parent[node] = up;
            reached[node] = true;
            found.push(node);
        }
    }
    const children = new Array(n).fill(0);
    for (let v = 1; v < n; v++) children[parent[v]]++;
    let count = 0;
    for (let v = 1; v < n; v++) {
        const mine = children[v];
        const above = children[parent[v]];
        if (mine > above) count++;
    }
    return count;
}
