function maximumScore(scores, edges) {
    const n = scores.length;
    const neighbours = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        neighbours[a].push(b);
        neighbours[b].push(a);
    }
    // Keep the three best-scoring neighbours of each node.
    const best = neighbours.map((ns) => [...ns].sort((p, q) => scores[q] - scores[p]).slice(0, 3));
    let answer = -1;
    for (const [a, b] of edges) {
        for (const [u, v] of [[a, b], [b, a]]) {
            for (const x of best[u]) {
                if (x === v) continue;
                for (const y of best[v]) {
                    if (y === u || y === x) continue;
                    answer = Math.max(answer, scores[x] + scores[u] + scores[v] + scores[y]);
                }
            }
        }
    }
    return answer;
}
