function countNodes(root) {
    if (!root) return 0;
    let leftLen = 0, rightLen = 0;
    for (let node = root; node; node = node.left) leftLen++;
    for (let node = root; node; node = node.right) rightLen++;
    // What the tree holds if all of its leftLen levels are full.
    const ifFull = 2 ** leftLen - 1;
    const full = leftLen === rightLen;
    if (full) return ifFull;
    // At least one child's subtree is full and returns at once.
    const leftCount = countNodes(root.left);
    const rightCount = countNodes(root.right);
    const total = 1 + leftCount + rightCount;
    return total;
}
