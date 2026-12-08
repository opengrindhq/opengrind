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
    const n = nodes.length;
    // The root is paired with every other node.
    if (adj.get(nodes[0]).size !== n - 1) return 0;
    const rank = new Map(nodes.map((v, i) => [v, i]));
    const anc = new Map();
    anc.set(nodes[0], new Set());
    let twin = false;
    for (let idx = 1; idx < n; idx++) {
        const v = nodes[idx];
        // The nearest earlier partner is the parent.
        let best = -1;
        for (const u of adj.get(v)) {
            if (rank.get(u) < idx && (best === -1 || rank.get(u) > rank.get(best))) best = u;
        }
        if (best === -1) return 0;
        const set = new Set(anc.get(best));
        set.add(best);
        anc.set(v, set);
        if (adj.get(best).size === adj.get(v).size) twin = true;
    }
    for (const [x, y] of pairs) {
        if (!anc.get(y).has(x) && !anc.get(x).has(y)) return 0;
    }
    let total = 0;
    for (const v of nodes) total += anc.get(v).size;
    if (total !== pairs.length) return 0;
    return twin ? 2 : 1;
}
