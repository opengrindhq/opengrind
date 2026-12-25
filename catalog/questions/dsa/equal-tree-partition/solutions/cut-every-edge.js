/**
 * @param {TreeNode} root
 * @return {boolean}
 */
function canSplitEvenly(root) {
    // Gather every node, and the whole tree's sum.
    const nodes = [];
    let whole = 0;
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        nodes.push(node);
        whole += node.val;
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    // Cut above each node other than the root: walk the piece below the cut and add it up.
    for (let i = 1; i < nodes.length; i++) {
        let below = 0;
        stack.push(nodes[i]);
        while (stack.length > 0) {
            const current = stack.pop();
            below += current.val;
            if (current.left) stack.push(current.left);
            if (current.right) stack.push(current.right);
        }
        const rest = whole - below;
        if (below === rest) return true;
    }
    return false;
}
