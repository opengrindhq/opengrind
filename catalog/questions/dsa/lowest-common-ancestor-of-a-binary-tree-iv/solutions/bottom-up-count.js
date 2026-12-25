/**
 * @param {TreeNode} root
 * @param {number[]} nodes
 * @return {number}
 */
function lowestCommonAncestor(root, nodes) {
    const targets = new Set(nodes);
    const order = [root];
    for (let i = 0; i < order.length; i++) {
        if (order[i].left) order.push(order[i].left);
        if (order[i].right) order.push(order[i].right);
    }
    const count = new Map();
    let answer = null;
    for (let i = order.length - 1; i >= 0; i--) {
        const node = order[i];
        const own = targets.has(node.val) ? 1 : 0;
        const left = node.left ? count.get(node.left.val) : 0;
        const right = node.right ? count.get(node.right.val) : 0;
        const total = own + left + right;
        count.set(node.val, total);
        if (answer === null && total === targets.size) answer = node.val;
    }
    return answer;
}
