function constructFromPrePost(preorder, postorder) {
    const position = new Map();
    postorder.forEach((value, i) => position.set(value, i));
    const build = (preStart, postStart, size) => {
        if (size === 0) return null;
        const root = new TreeNode(preorder[preStart]);
        if (size === 1) return root;
        const leftSize = position.get(preorder[preStart + 1]) - postStart + 1;
        root.left = build(preStart + 1, postStart, leftSize);
        root.right = build(preStart + 1 + leftSize, postStart + leftSize, size - 1 - leftSize);
        return root;
    };
    return build(0, 0, preorder.length);
}
