function findRedundantDirectedConnection(edges) {
    const n = edges.length;
    const parentOf = new Array(n + 1).fill(0);
    let first = null;
    let second = null;
    for (const [u, v] of edges) {
        if (parentOf[v] !== 0) {
            // v has two parent edges: the earlier one and this one.
            first = [parentOf[v], v];
            second = [u, v];
        } else {
            parentOf[v] = u;
        }
    }

    const group = Array.from({ length: n + 1 }, (_, i) => i);
    const find = (x) => {
        while (group[x] !== x) {
            group[x] = group[group[x]];
            x = group[x];
        }
        return x;
    };

    for (const [a, b] of edges) {
        const skipped = second !== null && a === second[0] && b === second[1];
        if (skipped) {
            continue;
        }
        const rootA = find(a);
        const rootB = find(b);
        if (rootA === rootB) {
            // A loop. If some node had two parents, the loop must go through the earlier of its two edges.
            return first !== null ? first : [a, b];
        }
        group[rootB] = rootA;
    }
    return second;
}
