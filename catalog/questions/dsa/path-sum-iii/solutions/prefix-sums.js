function pathSum(root, targetSum) {
    // counts holds how many times each running total occurs above the current node. The 0 is the total above the root.
    const counts = new Map([[0, 1]]);
    let found = 0;
    const visit = (node, above) => {
        if (!node) {
            return;
        }
        const total = above + node.val;
        const need = total - targetSum; // a path ending here matches if the total above its start is this
        const hits = counts.get(need) || 0;
        found += hits;
        counts.set(total, (counts.get(total) || 0) + 1);
        visit(node.left, total);
        visit(node.right, total);
        counts.set(total, counts.get(total) - 1); // no node still to come is below this one
    };
    visit(root, 0);
    return found;
}
