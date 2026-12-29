function findRoot(n, edges) {
    const links = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        links[a].push(b);
        links[b].push(a);
    }
    for (let root = 0; root < n; root++) {
        const parent = new Array(n).fill(-1);
        const children = new Array(n).fill(0);
        let most = 0;
        const order = [root];
        for (let i = 0; i < order.length; i++) {
            const node = order[i];
            const kids = links[node].filter((other) => other !== parent[node]);
            children[node] = kids.length;
            most = Math.max(most, children[node]);
            for (const kid of kids) {
                parent[kid] = node;
                order.push(kid);
            }
        }
        if (most <= 2) return root;
    }
    return -1;
}
