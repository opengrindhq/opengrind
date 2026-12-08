function countNodes(root) {
    if (!root) return 0;
    let leftLen = 0, rightLen = 0;
    for (let node = root; node; node = node.left) leftLen++;
    for (let node = root; node; node = node.right) rightLen++;
    // Every level is full, so the count is 2^height - 1.
    if (leftLen === rightLen) return 2 ** leftLen - 1;
    return 1 + countNodes(root.left) + countNodes(root.right);
}
