/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function findFrequentTreeSum(root) {
    const order = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        order.push(node);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    const totalOf = new Map();
    const counts = new Map();
    for (let i = order.length - 1; i >= 0; i--) {
        const node = order[i];
        const left = node.left ? totalOf.get(node.left) : 0;
        const right = node.right ? totalOf.get(node.right) : 0;
        const total = node.val + left + right;
        totalOf.set(node, total);
        const count = (counts.get(total) || 0) + 1;
        counts.set(total, count);
    }
    let best = 0;
    for (const c of counts.values()) best = Math.max(best, c);
    const result = [];
    for (const [total, c] of counts) {
        if (c === best) result.push(total);
    }
    return result;
}
