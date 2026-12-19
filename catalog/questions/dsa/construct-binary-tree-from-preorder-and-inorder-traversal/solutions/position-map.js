function buildTree(preorder, inorder) {
    const position = new Map();
    inorder.forEach((value, i) => position.set(value, i));
    const tasks = [{ lo: 0, hi: inorder.length, parent: null, side: null }];
    let root = null;
    let nextIndex = 0;
    while (tasks.length > 0) {
        const { lo, hi, parent, side } = tasks.pop();
        if (lo >= hi) {
            continue;
        }
        const value = preorder[nextIndex++];
        const node = new TreeNode(value);
        const mid = position.get(value);
        if (parent === null) {
            root = node;
        } else if (side === "left") {
            parent.left = node;
        } else {
            parent.right = node;
        }
        tasks.push({ lo: mid + 1, hi, parent: node, side: "right" });
        tasks.push({ lo, hi: mid, parent: node, side: "left" });
    }
    return root;
}
