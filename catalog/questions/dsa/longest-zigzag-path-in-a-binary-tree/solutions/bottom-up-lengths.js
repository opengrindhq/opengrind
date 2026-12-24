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
        let goLeft = 0, goRight = 0;
        if (node.left) {
            const afterLeft = rightLen.get(node.left);
            goLeft = 1 + afterLeft;
        }
        if (node.right) {
            const afterRight = leftLen.get(node.right);
            goRight = 1 + afterRight;
        }
        leftLen.set(node, goLeft);
        rightLen.set(node, goRight);
        best = Math.max(best, goLeft, goRight);
    }
    return best;
}
