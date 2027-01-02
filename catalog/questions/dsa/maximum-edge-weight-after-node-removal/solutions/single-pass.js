function maxEdgeAfterRemoval(node_count, from_nodes, to_nodes, weights, removed) {
    let best = 0;
    for (let i = 0; i < weights.length; i++) {
        const u = from_nodes[i], v = to_nodes[i], w = weights[i];
        const gone = u === removed || v === removed;  // the removed node can be either end
        if (!gone) best = Math.max(best, w);
    }
    return best;
}
