/**
 * @param {TreeNode} root
 * @return {boolean}
 */
function isValidBst(root) {
    const stack = [];
    let node = root;
    // Below every value, so the first value visited always passes.
    let previous = -Infinity;
    while (stack.length > 0 || node !== null) {
        // Go down the left side, keeping each node on the stack to come back to.
        while (node !== null) {
            stack.push(node);
            node = node.left;
        }
        const current = stack.pop();
        // A valid tree gives strictly increasing values in this walk, so one previous value is enough.
        if (current.val <= previous) return false;
        previous = current.val;
        node = current.right;
    }
    return true;
}
