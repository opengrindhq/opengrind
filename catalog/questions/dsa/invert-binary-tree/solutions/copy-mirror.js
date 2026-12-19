/**
 * @param {TreeNode} root
 * @return {TreeNode}
 */
function invertTree(root) {
    if (!root) {
        return null;
    }
    // The copy's left side is the mirrored right side, and its right side the mirrored left side.
    const left = invertTree(root.right);
    const right = invertTree(root.left);
    return new TreeNode(root.val, left, right);
}
