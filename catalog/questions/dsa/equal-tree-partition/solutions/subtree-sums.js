/**
 * @param {TreeNode} root
 * @return {boolean}
 */
function canSplitEvenly(root) {
    // Collect the nodes parents first, so walking the list backwards visits children before their parents.
    const order = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        order.push(node);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    const total = new Map();
    for (let i = order.length - 1; i >= 0; i--) {
        const node = order[i];
        let s = node.val;
        if (node.left) s += total.get(node.left);
        if (node.right) s += total.get(node.right);
        total.set(node, s);
    }
    const whole = total.get(root);
    for (let i = 1; i < order.length; i++) {
        if (2 * total.get(order[i]) === whole) return true;
    }
    return false;
}
