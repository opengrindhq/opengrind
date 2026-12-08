/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function postorderTraversal(root) {
    const result = [];
    const pending = [];
    let node = root;
    let last = null;
    while (pending.length > 0 || node !== null) {
        while (node !== null) {
            pending.push(node);
            node = node.left;
        }
        const top = pending[pending.length - 1];
        if (top.right !== null && top.right !== last) {
            node = top.right;
        } else {
            result.push(top.val);
            last = pending.pop();
        }
    }
    return result;
}
