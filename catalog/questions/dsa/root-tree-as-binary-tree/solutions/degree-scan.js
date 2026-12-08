function findRoot(n, edges) {
    const degree = new Array(n).fill(0);
    for (const [a, b] of edges) {
        degree[a]++;
        degree[b]++;
    }
    for (let node = 0; node < n; node++) {
        if (degree[node] <= 2) return node;
    }
    return -1;
}
