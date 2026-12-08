function smallestMaxIndegreeNode(edges) {
    const count = new Map();
    for (const [, target] of edges) count.set(target, (count.get(target) || 0) + 1);
    let top = 0;
    for (const c of count.values()) top = Math.max(top, c);
    let best = null;
    for (const [node, c] of count) {
        if (c === top && (best === null || node < best)) best = node;
    }
    return best;
}
