function constructFromPrePost(preorder, postorder) {
    if (preorder.length === 0) return null;
    const value = preorder[0];
    if (preorder.length === 1) {
        const leaf = new TreeNode(value);
        return leaf;
    }
    // The left side starts right after the root in preorder and ends at the left root's place in postorder.
    const leftRoot = preorder[1];
    const leftSize = postorder.indexOf(leftRoot) + 1;
    const leftPre = preorder.slice(1, 1 + leftSize), leftPost = postorder.slice(0, leftSize);
    const rightPre = preorder.slice(1 + leftSize), rightPost = postorder.slice(leftSize, -1);
    const root = new TreeNode(value);
    root.left = constructFromPrePost(leftPre, leftPost);
    root.right = constructFromPrePost(rightPre, rightPost);
    return root;
}
