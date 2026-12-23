function countNodes(root) {
    if (!root) return 0;
    const leftCount = countNodes(root.left);
    const rightCount = countNodes(root.right);
    const total = 1 + leftCount + rightCount;
    return total;
}
