function largestAllOnesSubtree(tree) {
    let best = 0;
    function visit(node) {
        if (!node) return 0;
        const left = visit(node.left);
        const right = visit(node.right);
        if (node.val === 1 && left >= 0 && right >= 0) {
            const size = left + right + 1;
            best = Math.max(best, size);
            return size;
        }
        return -1;
    }
    visit(tree);
    return best;
}
