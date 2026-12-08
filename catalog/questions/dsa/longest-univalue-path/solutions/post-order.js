/**
 * @param {TreeNode} root
 * @return {number}
 */
function longestUnivaluePath(root) {
    let best = 0;

    // Longest run of equal values going down from node, in edges.
    function down(node) {
        if (!node) {
            return 0;
        }
        const left = down(node.left);
        const right = down(node.right);
        // A branch counts only when its child holds the same value as node.
        const leftRun = node.left && node.left.val === node.val ? left + 1 : 0;
        const rightRun = node.right && node.right.val === node.val ? right + 1 : 0;
        best = Math.max(best, leftRun + rightRun);
        return Math.max(leftRun, rightRun);
    }

    down(root);
    return best;
}
