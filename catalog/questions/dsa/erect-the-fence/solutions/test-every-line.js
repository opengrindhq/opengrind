function outerTrees(trees) {
    const pts = trees;
    if (pts.length === 1) return [pts[0]];

    const fence = [];
    for (const p of pts) {
        for (const q of pts) {
            if (q === p) continue;
            const dx = q[0] - p[0], dy = q[1] - p[1];
            // Above 0: r is left of the line from p to q. Below 0: right of it. 0: on it.
            const sides = pts.map((r) => dx * (r[1] - p[1]) - dy * (r[0] - p[0]));
            const lowest = Math.min(...sides), highest = Math.max(...sides);
            // p is on the fence if no two trees are on opposite sides of the line.
            if (lowest >= 0 || highest <= 0) {
                fence.push(p);
                break;
            }
        }
    }
    return fence;
}
