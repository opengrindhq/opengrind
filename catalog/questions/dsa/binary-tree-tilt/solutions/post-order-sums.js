function findTilt(root) {
    let total = 0;
    const subtreeSum = (node) => {
        if (!node) return 0;
        const left = subtreeSum(node.left);
        const right = subtreeSum(node.right);
        total += Math.abs(left - right);
        return left + right + node.val;
    };
    subtreeSum(root);
    return total;
}
