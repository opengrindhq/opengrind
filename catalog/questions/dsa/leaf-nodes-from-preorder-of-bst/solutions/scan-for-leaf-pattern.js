function leafNodes(preorder) {
    const leaves = [];
    for (let i = 0; i + 2 < preorder.length; i++) {
        const value = preorder[i], first = preorder[i + 1], second = preorder[i + 2];
        // A node with -1 in both entries after it has no children.
        if (value !== -1 && first === -1 && second === -1) {
            leaves.push(value);
        }
    }
    return leaves;
}
