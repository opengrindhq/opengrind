function inorderSuccessor(root, target) {
    const pending = [];
    let node = root;
    let found = false;
    while (pending.length > 0 || node) {
        while (node) {
            pending.push(node);
            node = node.left;
        }
        node = pending.pop();
        if (found) return node.val;
        if (node.val === target) found = true;
        node = node.right;
    }
    return -1;
}
