function findTilt(root) {
    let total = 0;
    // Adds up every value in the subtree, from nothing.
    const subtreeSum = (node) => {
        if (!node) return 0;
        return node.val + subtreeSum(node.left) + subtreeSum(node.right);
    };
    const visit = (node) => {
        if (!node) return;
        const left = subtreeSum(node.left);
        const right = subtreeSum(node.right);
        const tilt = Math.abs(left - right);
        total += tilt;
        visit(node.left);
        visit(node.right);
    };
    visit(root);
    return total;
}
