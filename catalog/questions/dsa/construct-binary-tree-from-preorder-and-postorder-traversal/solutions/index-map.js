function constructFromPrePost(preorder, postorder) {
    const position = new Map();
    postorder.forEach((value, i) => position.set(value, i));
    const build = (preStart, postStart, size) => {
        if (size === 0) return null;
        const value = preorder[preStart];
        if (size === 1) {
            const leaf = new TreeNode(value);
            return leaf;
        }
        const leftRoot = preorder[preStart + 1];
        const leftEnd = position.get(leftRoot);
        const leftSize = leftEnd - postStart + 1;
        const rightSize = size - 1 - leftSize;
        const root = new TreeNode(value);
        root.left = build(preStart + 1, postStart, leftSize);
        root.right = build(preStart + 1 + leftSize, postStart + leftSize, rightSize);
        return root;
    };
    return build(0, 0, preorder.length);
}
