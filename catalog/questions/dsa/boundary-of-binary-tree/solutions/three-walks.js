function boundaryOfBinaryTree(root) {
    if (!root) return [];
    const result = [root.val];

    // The left side, top down, up to its first leaf.
    let leftNode = root.left;
    while (leftNode && (leftNode.left || leftNode.right)) {
        result.push(leftNode.val);
        leftNode = leftNode.left ? leftNode.left : leftNode.right;
    }

    // The leaves, left to right. Starting below the root keeps a lone root from counting as a leaf.
    function collectLeaves(node) {
        if (!node) return;
        const leaf = !node.left && !node.right;
        if (leaf) {
            result.push(node.val);
            return;
        }
        collectLeaves(node.left);
        collectLeaves(node.right);
    }
    collectLeaves(root.left);
    collectLeaves(root.right);

    // The right side is met top down, so it is held in a list of its own and added in reverse.
    const right = [];
    let rightNode = root.right;
    while (rightNode && (rightNode.left || rightNode.right)) {
        right.push(rightNode.val);
        rightNode = rightNode.right ? rightNode.right : rightNode.left;
    }
    result.push(...right.reverse());
    return result;
}
