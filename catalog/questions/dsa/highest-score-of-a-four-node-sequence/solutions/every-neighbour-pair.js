function maximumScore(scores, edges) {
    const n = scores.length;
    const neighbours = Array.from({ length: n }, () => []);
    for (const [p, q] of edges) {
        neighbours[p].push(q);
        neighbours[q].push(p);
    }
    let answer = -1;
    for (const [a, b] of edges) {
        // The best sequence with a and b in the middle.
        let here = -1;
        let path = [];
        for (const [u, v] of [[a, b], [b, a]]) {
            // u and v are the middle pair: x is next to u, y is next to v.
            for (const x of neighbours[u]) {
                if (x === v) continue;
                for (const y of neighbours[v]) {
                    if (y === u || y === x) continue;
                    const total = scores[x] + scores[u] + scores[v] + scores[y];
                    if (total > here) {
                        here = total;
                        path = [x, u, v, y];
                    }
                }
            }
        }
        answer = Math.max(answer, here);
    }
    return answer;
}
