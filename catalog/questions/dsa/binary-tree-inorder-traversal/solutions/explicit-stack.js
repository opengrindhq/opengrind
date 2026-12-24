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
        const top = pending.pop();
        result.push(top.val);
        node = top.right;
    }
    return result;
}
