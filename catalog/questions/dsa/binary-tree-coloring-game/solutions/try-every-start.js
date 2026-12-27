function btreeGameWinningMove(root, n, x) {
    // A node touches its parent and its children.
    const touching = Array.from({ length: n + 1 }, () => []);
    const nodes = [root];
    for (const node of nodes) { // the list grows as we walk it
        for (const child of [node.left, node.right]) {
            if (child === null) continue;
            nodes.push(child);
            touching[node.val].push(child.val);
            touching[child.val].push(node.val);
        }
    }

    // The color takes every free node that touches one of its own.
    const spread = (mine, theirs) => {
        for (const here of [...mine]) {
            for (const there of touching[here]) {
                if (!theirs.has(there)) mine.add(there);
            }
        }
    };

    let best = 0;
    for (const start of nodes) {
        const y = start.val;
        if (y === x) continue;
        // In each round red takes every free node it touches, then blue does the same.
        const red = new Set([x]);
        const blue = new Set([y]);
        while (red.size + blue.size < n) {
            spread(red, blue);
            spread(blue, red);
        }
        best = Math.max(best, blue.size);
    }
    return best > n - best;
}
