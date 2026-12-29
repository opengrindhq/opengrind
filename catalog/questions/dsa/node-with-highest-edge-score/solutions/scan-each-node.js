function edgeScore(edges) {
    let best = 0;
    let bestScore = -1;
    for (let node = 0; node < edges.length; node++) {
        let total = 0;
        for (let label = 0; label < edges.length; label++) {
            const target = edges[label];
            if (target === node) total += label;
        }
        if (total > bestScore) {
            best = node;
            bestScore = total;
        }
    }
    return best;
}
