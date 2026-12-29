function constructCompleteTree(values) {
    const root = new TreeNode(values[0]);
    for (let k = 1; k < values.length; k++) {
        const child = new TreeNode(values[k]);
        // Read the tree level by level until a node has room. head marks the front of the queue.
        const queue = [root];
        let head = 0;
        while (head < queue.length) {
            const node = queue[head++];
            if (node.left === null) {
                node.left = child;
                break;
            }
            if (node.right === null) {
                node.right = child;
                break;
            }
            queue.push(node.left);
            queue.push(node.right);
        }
    }
    return root;
}
