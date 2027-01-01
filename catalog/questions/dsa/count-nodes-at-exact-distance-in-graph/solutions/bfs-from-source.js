function countAtDistance(n, edges, queries) {
    const adj = Array.from({length: n + 1}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const answers = [];
    for (const [s, t] of queries) {
        const dist = new Array(n + 1).fill(-1);
        dist[s] = 0;
        const queue = [s];
        for (let head = 0; head < queue.length; head++) {
            const u = queue[head];
            const far = dist[u] + 1;
            for (const w of adj[u]) {
                if (dist[w] < 0) {
                    dist[w] = far;
                    queue.push(w);
                }
            }
        }
        let count = 0;
        for (let i = 1; i <= n; i++) {
            if (dist[i] === t) count++;
        }
        answers.push(count);
    }
    return answers;
}
