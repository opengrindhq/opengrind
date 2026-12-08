/**
 * @param {TreeNode} root
 * @param {number} targetSum
 * @return {boolean}
 */
function hasPathSum(root, targetSum) {
    if (!root) {
        return false;
    }
    const stack = [[root, targetSum - root.val]];
    while (stack.length > 0) {
        const [node, leftover] = stack.pop();
        if (!node.left && !node.right) {
            if (leftover === 0) {
                return true;
            }
            continue;
        }
        if (node.right) {
            stack.push([node.right, leftover - node.right.val]);
        }
        if (node.left) {
            stack.push([node.left, leftover - node.left.val]);
        }
    }
    return false;
}
