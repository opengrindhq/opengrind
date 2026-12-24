/**
 * @param {TreeNode} root1
 * @param {TreeNode} root2
 * @return {TreeNode}
 */
function mergeTrees(root1, root2) {
    // An empty side ends the work here: the other tree's part is already the answer.
    if (!root1) {
        return root2;
    }
    if (!root2) {
        return root1;
    }
    const merged = new TreeNode(root1.val + root2.val);
    merged.left = mergeTrees(root1.left, root2.left);
    merged.right = mergeTrees(root1.right, root2.right);
    return merged;
}
