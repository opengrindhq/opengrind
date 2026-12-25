function findTilt(root) {
    let total = 0;
    const subtreeSum = (node) => {
        if (!node) return 0;
        const left = subtreeSum(node.left);
        const right = subtreeSum(node.right);
        const tilt = Math.abs(left - right);
        total += tilt;
        const subtree = left + right + node.val;
        return subtree;
    };
    subtreeSum(root);
    return total;
}
