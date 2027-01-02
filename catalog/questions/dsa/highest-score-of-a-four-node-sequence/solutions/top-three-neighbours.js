function maximumScore(scores, edges) {
    const n = scores.length;
    const neighbours = Array.from({ length: n }, () => []);
    for (const [p, q] of edges) {
        neighbours[p].push(q);
        neighbours[q].push(p);
    }
    // Best score first, then keep three: two other nodes can rule out at most two of them.
    for (const ns of neighbours) ns.sort((p, q) => scores[q] - scores[p]);
    const best = neighbours.map((ns) => ns.slice(0, 3));
    let answer = -1;
    for (const [a, b] of edges) {
        // The best sequence with a and b in the middle.
        let here = -1;
        let path = [];
        for (const [u, v] of [[a, b], [b, a]]) {
            // u and v are the middle pair: x is next to u, y is next to v.
            for (const x of best[u]) {
                if (x === v) continue;
                for (const y of best[v]) {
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
