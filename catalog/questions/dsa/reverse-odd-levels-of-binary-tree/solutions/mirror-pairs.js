/**
 * @param {TreeNode} root
 * @return {TreeNode}
 */
function reverseOddLevels(root) {
    function swapMirrored(left, right, level) {
        if (left === null) return;
        if (level % 2 === 1) {
            [left.val, right.val] = [right.val, left.val];
        }
        swapMirrored(left.left, right.right, level + 1);
        swapMirrored(left.right, right.left, level + 1);
    }
    if (root !== null && root.left !== null) swapMirrored(root.left, root.right, 1);
    return root;
}
