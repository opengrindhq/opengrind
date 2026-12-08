function toList(root) {
    let head = null, last = null, node = root;
    const stack = [];
    while (stack.length > 0 || node) {
        while (node) {
            stack.push(node);
            node = node.left;
        }
        node = stack.pop();
        const after = node.right;
        if (last) last.right = node;
        else head = node;
        node.left = last;
        last = node;
        node = after;
    }
    return head;
}
