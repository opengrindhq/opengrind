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
        let total = targets.has(node.val) ? 1 : 0;
        if (node.left) total += count.get(node.left.val);
        if (node.right) total += count.get(node.right.val);
        count.set(node.val, total);
        if (answer === null && total === targets.size) answer = node.val;
    }
    return answer;
}
