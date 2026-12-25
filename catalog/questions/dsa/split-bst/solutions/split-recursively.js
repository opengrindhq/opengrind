/**
 * @param {TreeNode} root
 * @param {number} target
 * @return {TreeNode[]}
 */
function splitBst(root, target) {
    // Splits the subtree at node. Returns the top of its small part and of its big part.
    function split(node) {
        if (!node) return [null, null];
        let parts;
        if (node.val <= target) {
            const [small, big] = split(node.right);
            node.right = small;
            parts = [node, big];
        } else {
            const [small, big] = split(node.left);
            node.left = big;
            parts = [small, node];
        }
        return parts;
    }

    const [small, big] = split(root);
    return [small, big];
}
