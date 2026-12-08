/**
 * @param {TreeNode} root
 * @return {boolean}
 */
function isFullBinaryTree(root) {
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (Boolean(node.left) !== Boolean(node.right)) return false;
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    return true;
}
