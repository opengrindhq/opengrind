function buildTree(inorder, postorder) {
    function build(inLo, inHi, postLo, postHi) {
        // Positions inLo to inHi - 1 of inorder and postLo to postHi - 1 of postorder describe the same subtree.
        if (inLo >= inHi) return null;
        const rootAt = postHi - 1;
        const rootValue = postorder[rootAt];
        const mid = inorder.indexOf(rootValue, inLo);
        const leftSize = mid - inLo;
        const postMid = postLo + leftSize;
        const node = new TreeNode(rootValue);
        node.left = build(inLo, mid, postLo, postMid);
        node.right = build(mid + 1, inHi, postMid, rootAt);
        return node;
    }

    return build(0, inorder.length, 0, postorder.length);
}
