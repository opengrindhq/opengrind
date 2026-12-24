function increasingBST(root) {
    const order = [];
    const stack = [];
    let node = root;
    while (stack.length > 0 || node !== null) {
        while (node !== null) {
            stack.push(node);
            node = node.left;
        }
        node = stack.pop();
        order.push(node);
        node = node.right;
    }
    const dummy = new TreeNode(0, null, null);
    let tail = dummy;
    for (const item of order) {
        item.left = null;
        tail.right = item;
        tail = item;
    }
    tail.right = null;
    return dummy.right;
}
