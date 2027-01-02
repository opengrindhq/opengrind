function maxEdgeAfterRemoval(node_count, from_nodes, to_nodes, weights, removed) {
    const links = Array.from({ length: node_count }, () => []);  // links[a] holds [b, w] for every edge a - b
    for (let i = 0; i < weights.length; i++) {
        const u = from_nodes[i], v = to_nodes[i], w = weights[i];
        links[u].push([v, w]);
        links[v].push([u, w]);
    }

    let best = 0;
    for (let node = 0; node < node_count; node++) {
        if (node === removed) continue;
        for (const [other, w] of links[node]) {
            if (other !== removed) best = Math.max(best, w);
        }
    }
    return best;
}
