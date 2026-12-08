function maxEdgeAfterRemoval(node_count, from_nodes, to_nodes, weights, removed) {
    let best = 0;
    for (let i = 0; i < weights.length; i++) {
        if (from_nodes[i] !== removed && to_nodes[i] !== removed) best = Math.max(best, weights[i]);
    }
    return best;
}
