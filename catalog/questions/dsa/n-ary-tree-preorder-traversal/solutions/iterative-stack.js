function preorder(root) {
    if (!root) return [];
    const out = [];
    const stack = [root];
    while (stack.length) {
        const node = stack.pop();
        out.push(node.val);
        for (let i = node.children.length - 1; i >= 0; i--) {
            stack.push(node.children[i]);
        }
    }
    return out;
}
