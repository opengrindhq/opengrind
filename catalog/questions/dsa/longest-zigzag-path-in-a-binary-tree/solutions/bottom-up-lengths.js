/**
 * @param {TreeNode} root
 * @return {number}
 */
function longestZigZag(root) {
    if (root === null) {
        return 0;
    }
    // Parents come before their children in this order, so reading it backwards visits children first.
    const order = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        order.push(node);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    // leftLen: the longest zigzag that starts at the node with a left step. rightLen is the mirror.
    const leftLen = new Map();
    const rightLen = new Map();
    let best = 0;
    for (let i = order.length - 1; i >= 0; i--) {
        const node = order[i];
        leftLen.set(node, node.left ? 1 + rightLen.get(node.left) : 0);
        rightLen.set(node, node.right ? 1 + leftLen.get(node.right) : 0);
        best = Math.max(best, leftLen.get(node), rightLen.get(node));
    }
    return best;
}
