function getAllElements(root1, root2) {
    const first = inOrder(root1);
    const second = inOrder(root2);
    const out = [];
    let i = 0, j = 0;
    while (i < first.length && j < second.length) {
        if (first[i] <= second[j]) out.push(first[i++]);
        else out.push(second[j++]);
    }
    while (i < first.length) out.push(first[i++]);
    while (j < second.length) out.push(second[j++]);
    return out;
}

// The values of one tree, smallest first, walked with an explicit stack.
function inOrder(root) {
    const values = [], stack = [];
    let node = root;
    while (node || stack.length > 0) {
        while (node) {
            stack.push(node);
            node = node.left;
        }
        const top = stack.pop();
        values.push(top.val);
        node = top.right;
    }
    return values;
}
