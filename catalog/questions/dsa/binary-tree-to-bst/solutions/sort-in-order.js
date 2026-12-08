function binaryTreeToBst(root) {
    const nodes = [];
    const stack = [];
    let node = root;
    while (stack.length > 0 || node) {
        while (node) {
            stack.push(node);
            node = node.left;
        }
        node = stack.pop();
        nodes.push(node);
        node = node.right;
    }
    const values = nodes.map(n => n.val).sort((a, b) => a - b);
    nodes.forEach((n, i) => { n.val = values[i]; });
    return root;
}
