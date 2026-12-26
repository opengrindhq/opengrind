/**
 * @param {TreeNode} root
 * @return {TreeNode}
 */
function reverseOddLevels(root) {
    // left and right sit on the same level and face each other.
    function swapMirrored(left, right, level) {
        if (left === null) return;
        const odd = level % 2 === 1;
        if (odd) {
            [left.val, right.val] = [right.val, left.val];
        }
        const nextLevel = level + 1;
        swapMirrored(left.left, right.right, nextLevel);
        swapMirrored(left.right, right.left, nextLevel);
    }
    if (root !== null && root.left !== null) {
        const nextLevel = 1;
        swapMirrored(root.left, root.right, nextLevel);
    }
    return root;
}
