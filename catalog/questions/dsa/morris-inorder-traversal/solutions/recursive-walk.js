/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function inorderTraversal(root) {
    const out = [];

    function visit(node) {
        if (node === null) return;
        visit(node.left);
        const value = node.val;
        out.push(value);
        visit(node.right);
    }

    visit(root);
    return out;
}
