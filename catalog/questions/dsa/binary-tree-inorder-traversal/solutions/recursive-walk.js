/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function inorderTraversal(root) {
    const result = [];

    function visit(node) {
        if (node === null) return;
        visit(node.left);
        const value = node.val;
        result.push(value);
        visit(node.right);
    }

    visit(root);
    return result;
}
