function canSplitEqual(adj, k) {
    const n = adj.length;
    if (n % k !== 0) return false;
    const need = n / k;
    let cuts = 0;
    for (let a = 0; a < n; a++) {
        for (const b of adj[a]) {
            if (a > b) continue; // each edge once
            // Count the nodes on b's side of the edge, never stepping back over it.
            let count = 0;
            const todo = [[b, a]];
            while (todo.length > 0) {
                const [u, came] = todo.pop();
                count++;
                for (const v of adj[u]) {
                    if (v !== came) todo.push([v, u]);
                }
            }
            const rest = count % need;
            if (rest === 0) cuts++;
        }
    }
    return cuts === k - 1;
}
