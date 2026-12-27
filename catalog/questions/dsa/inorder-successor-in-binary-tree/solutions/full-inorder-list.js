function inorderSuccessor(root, target) {
    const order = [];
    const pending = [];
    let node = root;
    while (pending.length > 0 || node) {
        while (node) {
            pending.push(node);
            node = node.left;
        }
        const visited = pending.pop();
        order.push(visited.val);
        node = visited.right;
    }
    const i = order.indexOf(target);
    return i + 1 < order.length ? order[i + 1] : -1;
}
