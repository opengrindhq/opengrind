function evaluateTree(root) {
    if (root.left === null) return root.val === 1;
    const left = evaluateTree(root.left);
    const right = evaluateTree(root.right);
    return root.val === 2 ? (left || right) : (left && right);
}
