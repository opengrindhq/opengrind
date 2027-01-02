function largestAllOnesSubtree(tree) {
    let best = 0;
    // Reports the size of the island with this node on top, or -1 when its subtree holds water.
    function visit(node) {
        if (!node) return 0;
        const left = visit(node.left);
        const right = visit(node.right);
        const isIsland = node.val === 1 && left >= 0 && right >= 0;
        const report = isIsland ? left + right + 1 : -1;
        best = Math.max(best, report);
        return report;
    }
    visit(tree);
    return best;
}
