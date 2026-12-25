/**
 * @param {TreeNode} root
 * @return {boolean}
 */
function canSplitEvenly(root) {
    // Parents come before their children in this order, so reading it backwards handles children first.
    const order = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        order.push(node);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    const totalOf = new Map();
    for (let i = order.length - 1; i >= 0; i--) {
        const node = order[i];
        const left = node.left ? totalOf.get(node.left) : 0;
        const right = node.right ? totalOf.get(node.right) : 0;
        const total = node.val + left + right;
        totalOf.set(node, total);
    }
    const whole = totalOf.get(root);
    // The root comes first in the list. It has no edge above it, so it is skipped.
    for (let i = 1; i < order.length; i++) {
        const cut = order[i];
        const below = totalOf.get(cut);
        const rest = whole - below;
        if (below === rest) return true;
    }
    return false;
}
