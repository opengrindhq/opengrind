/**
 * @param {TreeNode} root
 * @return {boolean}
 */
function isBalanced(root) {
    // Returns the height, or -1 when some node below is unbalanced.
    function height(node) {
        if (node === null) return 0;
        const left = height(node.left);
        if (left < 0) return -1;
        const right = height(node.right);
        if (right < 0) return -1;
        const gap = Math.abs(left - right);
        if (gap > 1) return -1;
        const taller = Math.max(left, right);
        return 1 + taller;
    }
    return height(root) !== -1;
}
