function boundaryOfBinaryTree(root) {
    if (!root) return [];
    const result = [root.val];

    const isLeaf = (n) => !n.left && !n.right;

    let node = root.left;
    while (node && !isLeaf(node)) {
        result.push(node.val);
        node = node.left ? node.left : node.right;
    }

    function collect(n) {
        if (!n) return;
        if (isLeaf(n)) {
            result.push(n.val);
            return;
        }
        collect(n.left);
        collect(n.right);
    }
    collect(root.left);
    collect(root.right);

    const right = [];
    node = root.right;
    while (node && !isLeaf(node)) {
        right.push(node.val);
        node = node.right ? node.right : node.left;
    }
    result.push(...right.reverse());
    return result;
}
