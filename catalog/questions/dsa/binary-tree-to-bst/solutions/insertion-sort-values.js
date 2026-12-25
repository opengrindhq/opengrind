function binaryTreeToBst(root) {
    const nodes = [];
    const stack = [];
    let node = root;
    let count = 0;
    while (stack.length > 0 || node) {
        while (node) {
            stack.push(node);
            node = node.left;
        }
        node = stack.pop();
        nodes.push(node);
        count = nodes.length;
        node = node.right;
    }
    const values = [];
    for (const n of nodes) {
        const taken = n.val;
        values.push(taken);
        let i = values.length - 1;
        while (i > 0 && values[i - 1] > taken) {
            values[i] = values[i - 1];
            i--;
        }
        values[i] = taken;
    }
    for (let k = 0; k < count; k++) nodes[k].val = values[k];
    return root;
}
