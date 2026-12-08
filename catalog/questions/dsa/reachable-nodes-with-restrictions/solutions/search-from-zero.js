function reachableNodes(n, edges, restricted) {
    const blocked = new Array(n).fill(false);
    for (const r of restricted) blocked[r] = true;

    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }

    const seen = new Array(n).fill(false);
    seen[0] = true;
    const stack = [0];
    let count = 0;
    while (stack.length > 0) {
        const node = stack.pop();
        count++;
        for (const nxt of adj[node]) {
            // A node is pushed once, and never if it is blocked.
            if (!seen[nxt] && !blocked[nxt]) {
                seen[nxt] = true;
                stack.push(nxt);
            }
        }
    }
    return count;
}
