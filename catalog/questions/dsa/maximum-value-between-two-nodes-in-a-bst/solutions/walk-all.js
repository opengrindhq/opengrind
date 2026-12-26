/**
 * @param {TreeNode} root
 * @param {number} x
 * @param {number} y
 * @return {number}
 */
function maxBetween(root, x, y) {
    const low = Math.min(x, y), high = Math.max(x, y);
    let best = null;
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (node === null) continue;
        const value = node.val;
        if (low <= value && value <= high && (best === null || value > best)) best = value;
        stack.push(node.left);
        stack.push(node.right);
    }
    return best;
}
