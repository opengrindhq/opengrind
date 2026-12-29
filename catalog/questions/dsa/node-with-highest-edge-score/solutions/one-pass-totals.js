function edgeScore(edges) {
    const score = new Array(edges.length).fill(0);
    for (let label = 0; label < edges.length; label++) {
        const target = edges[label];
        score[target] += label;
    }
    let best = 0;
    for (let node = 1; node < edges.length; node++) {
        const top = score[best];
        if (score[node] > top) best = node;
    }
    return best;
}
