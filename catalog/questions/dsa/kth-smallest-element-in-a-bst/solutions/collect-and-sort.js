/**
 * @param {TreeNode} root
 * @param {number} k
 * @return {number}
 */
function kthSmallest(root, k) {
    const values = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        values.push(node.val);
        if (node.left !== null) stack.push(node.left);
        if (node.right !== null) stack.push(node.right);
    }
    const ordered = [...values].sort((a, b) => a - b);
    return ordered[k - 1];
}
