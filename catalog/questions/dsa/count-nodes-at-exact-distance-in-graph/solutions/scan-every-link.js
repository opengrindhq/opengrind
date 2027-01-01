function countAtDistance(n, edges, queries) {
    const answers = [];
    for (const [s, t] of queries) {
        const dist = new Array(n + 1).fill(-1);
        dist[s] = 0;
        for (let d = 0; d < t; d++) {
            const far = d + 1;
            for (const [u, v] of edges) {
                if (dist[u] === d && dist[v] < 0) {
                    dist[v] = far;
                } else if (dist[v] === d && dist[u] < 0) {
                    dist[u] = far;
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
