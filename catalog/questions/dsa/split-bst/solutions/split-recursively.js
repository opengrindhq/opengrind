/**
 * @param {TreeNode} root
 * @param {number} target
 * @return {TreeNode[]}
 */
function splitBst(root, target) {
    // Returns the roots of the small part and the big part of the subtree at node.
    function split(node) {
        if (!node) return [null, null];
        if (node.val <= target) {
            const [small, big] = split(node.right);
            node.right = small;
            return [node, big];
        }
        const [small, big] = split(node.left);
        node.left = big;
        return [small, node];
    }
    return split(root);
}
