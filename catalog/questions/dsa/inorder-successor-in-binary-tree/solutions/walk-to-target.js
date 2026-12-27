function inorderSuccessor(root, target) {
    const pending = [];
    let node = root;
    let found = false;
    while (pending.length > 0 || node) {
        while (node) {
            pending.push(node);
            node = node.left;
        }
        const visited = pending.pop();
        if (found) return visited.val;
        if (visited.val === target) found = true;
        node = visited.right;
    }
    return -1;
}
