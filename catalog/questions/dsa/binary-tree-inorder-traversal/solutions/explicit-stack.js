/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function inorderTraversal(root) {
    const result = [];
    const pending = [];
    let node = root;
    while (pending.length > 0 || node !== null) {
        while (node !== null) {
            pending.push(node);
            node = node.left;
        }
        node = pending.pop();
        result.push(node.val);
        node = node.right;
    }
    return result;
}
