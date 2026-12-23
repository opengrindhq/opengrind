function preorderTraversal(root) {
    if (root === null) return [];
    const left = preorderTraversal(root.left);
    const right = preorderTraversal(root.right);
    // joined: this node, then its whole left side, then its whole right side.
    const joined = [root.val].concat(left, right);
    return joined;
}
