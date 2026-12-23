/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function postorderTraversal(root) {
    const result = [];

    function visit(node) {
        if (node === null) return;
        visit(node.left);
        visit(node.right);
        const value = node.val;
        result.push(value);
    }

    visit(root);
    return result;
}
