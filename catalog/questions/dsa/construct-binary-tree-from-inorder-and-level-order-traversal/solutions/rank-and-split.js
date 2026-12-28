function constructTree(inorder, levelOrder) {
    // rank maps each value to its place in the level order: a smaller place is never lower in the tree.
    const rank = new Map();
    levelOrder.forEach((value, place) => rank.set(value, place));

    // inorder[lo..hi-1] holds one whole subtree.
    function build(lo, hi) {
        const size = hi - lo;
        if (size === 0) return null;
        let top = lo;
        let best = rank.get(inorder[lo]);
        for (let i = lo + 1; i < hi; i++) {
            const place = rank.get(inorder[i]);
            if (place < best) {
                top = i;
                best = place;
            }
        }
        const rootValue = inorder[top];
        const root = new TreeNode(rootValue);
        root.left = build(lo, top);
        root.right = build(top + 1, hi);
        return root;
    }

    return build(0, inorder.length);
}
