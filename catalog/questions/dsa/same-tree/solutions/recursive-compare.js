/**
 * @param {TreeNode} p
 * @param {TreeNode} q
 * @return {boolean}
 */
function isSameTree(p, q) {
    // p and q are the nodes in one place of the two trees; null is an empty place.
    if (!p || !q) {
        // Two empty places agree; a node against an empty place does not.
        return !p && !q;
    }
    return p.val === q.val && isSameTree(p.left, q.left) && isSameTree(p.right, q.right);
}
