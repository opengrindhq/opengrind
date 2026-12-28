/**
 * @param {number[][]} pairs
 * @return {number}
 */
function checkWays(pairs) {
    const adj = new Map();
    for (const [x, y] of pairs) {
        if (!adj.has(x)) adj.set(x, new Set());
        if (!adj.has(y)) adj.set(y, new Set());
        adj.get(x).add(y);
        adj.get(y).add(x);
    }
    // Most pairs first; labels stay ascending among equal counts.
    const nodes = [...adj.keys()].sort((a, b) => adj.get(b).size - adj.get(a).size || a - b);
    const counts = nodes.map((v) => adj.get(v).size);
    const n = nodes.length;
    // The root is paired with every other node.
    if (counts[0] !== n - 1) return 0;
    const rank = new Map(nodes.map((v, i) => [v, i]));
    // The tree is a list of [node, parent], and anc holds every node above each node.
    const tree = [[nodes[0], null]];
    const anc = new Map();
    anc.set(nodes[0], new Set());
    let twin = false;
    for (let idx = 1; idx < n; idx++) {
        const v = nodes[idx];
        // The nearest earlier partner is the deepest ancestor, which is the parent.
        let p = -1;
        for (const u of adj.get(v)) {
            if (rank.get(u) < idx && (p === -1 || rank.get(u) > rank.get(p))) p = u;
        }
        if (p === -1) return 0;
        tree.push([v, p]);
        const above = new Set(anc.get(p));
        above.add(p);
        anc.set(v, above);
        const parentPairs = counts[rank.get(p)];
        const ownPairs = counts[idx];
        // A parent with as many pairs as its child has only that child, so the two can swap places.
        if (parentPairs === ownPairs) twin = true;
    }
    // Every pair must be an ancestor link, and the tree must have no other links.
    for (const [x, y] of pairs) {
        if (!anc.get(y).has(x) && !anc.get(x).has(y)) return 0;
    }
    let links = 0;
    for (const v of nodes) links += anc.get(v).size;
    if (links !== pairs.length) return 0;
    return twin ? 2 : 1;
}
