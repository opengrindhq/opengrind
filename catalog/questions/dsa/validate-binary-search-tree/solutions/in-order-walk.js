/**
 * @param {TreeNode} root
 * @return {boolean}
 */
function isValidBst(root) {
    const stack = [];
    let node = root;
    let previous = -Infinity;
    while (stack.length > 0 || node != null) {
        while (node != null) {
            stack.push(node);
            node = node.left;
        }
        node = stack.pop();
        // A valid tree gives strictly increasing values in this walk, so one previous value is enough.
        if (node.val <= previous) return false;
        previous = node.val;
        node = node.right;
    }
    return true;
}
