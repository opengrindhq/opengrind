function sumOfLeftLeaves(root) {
    if (!root) {
        return 0;
    }
    let total = 0;
    // Each entry pairs a node with whether it is the left child of its parent. The root has no parent.
    const stack = [[root, false]];
    while (stack.length > 0) {
        const [node, isLeft] = stack.pop();
        if (!node.left && !node.right) {
            if (isLeft) {
                total += node.val;
            }
            continue;
        }
        if (node.left) {
            stack.push([node.left, true]);
        }
        if (node.right) {
            stack.push([node.right, false]);
        }
    }
    return total;
}
