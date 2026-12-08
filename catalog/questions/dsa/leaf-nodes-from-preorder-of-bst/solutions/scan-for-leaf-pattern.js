function leafNodes(preorder) {
    const leaves = [];
    for (let i = 0; i + 2 < preorder.length; i++) {
        if (preorder[i] !== -1 && preorder[i + 1] === -1 && preorder[i + 2] === -1) {
            leaves.push(preorder[i]);
        }
    }
    return leaves;
}
