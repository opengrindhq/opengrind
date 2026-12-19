function buildTree(preorder, inorder) {
    const root = new TreeNode(preorder[0]);
    // A piece is a node and the preorder and inorder lists of its subtree.
    const work = [[root, preorder, inorder]];
    while (work.length > 0) {
        const [node, pre, ino] = work.pop();
        const k = ino.indexOf(pre[0]);
        const leftPre = pre.slice(1, k + 1);
        const leftIno = ino.slice(0, k);
        const rightPre = pre.slice(k + 1);
        const rightIno = ino.slice(k + 1);
        if (leftPre.length > 0) {
            node.left = new TreeNode(leftPre[0]);
            work.push([node.left, leftPre, leftIno]);
        }
        if (rightPre.length > 0) {
            node.right = new TreeNode(rightPre[0]);
            work.push([node.right, rightPre, rightIno]);
        }
    }
    return root;
}
