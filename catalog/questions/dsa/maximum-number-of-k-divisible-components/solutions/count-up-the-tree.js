function maxKDivisibleComponents(n, edges, values, k) {
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [];
    const pending = [0];
    seen[0] = true;
    while (pending.length > 0) {
        const node = pending.pop();
        order.push(node);
        for (const nxt of adj[node]) {
            if (!seen[nxt]) {
                seen[nxt] = true;
                parent[nxt] = node;
                pending.push(nxt);
            }
        }
    }
    const rem = values.map((v) => v % k);
    let count = 0;
    for (let i = n - 1; i >= 0; i--) {
        const node = order[i];
        const p = parent[node];
        const left = rem[node];  // complete: every node below has been taken already
        if (left === 0) {
            count++;  // a finished piece: it can be cut off, and adds nothing to its parent
        } else if (p !== -1) {
            const total = rem[p] + left;
            rem[p] = total % k;
        }
    }
    return count;
}
