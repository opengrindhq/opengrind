/**
 * @param {TreeNode} root
 * @return {number}
 */
function goodNodes(root) {
    if (!root) {
        return 0;
    }
    // Record each node's parent by walking the tree once.
    const parent = new Map();
    const nodes = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        nodes.push(node);
        for (const child of [node.left, node.right]) {
            if (child) {
                parent.set(child, node);
                stack.push(child);
            }
        }
    }
    let count = 0;
    for (const node of nodes) {
        let good = true;
        let current = node;
        while (current) {
            const value = current.val;
            if (value > node.val) {
                good = false;
                break;
            }
            current = parent.get(current);
        }
        if (good) {
            count++;
        }
    }
    return count;
}
