function constructTree(inorder, levelOrder) {
    const rank = new Map();
    levelOrder.forEach((value, i) => rank.set(value, i));

    function build(lo, hi) {
        if (lo >= hi) return null;
        let top = lo;
        for (let i = lo + 1; i < hi; i++) {
            if (rank.get(inorder[i]) < rank.get(inorder[top])) top = i;
        }
        const root = new TreeNode(inorder[top]);
        root.left = build(lo, top);
        root.right = build(top + 1, hi);
        return root;
    }

    return build(0, inorder.length);
}
