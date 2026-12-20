/**
 * @param {TreeNode} root
 * @return {boolean}
 */
function isValidBst(root) {
    // Each entry is a node and the open range its value must fall strictly inside: above low, below high.
    const stack = [[root, -Infinity, Infinity]];
    while (stack.length > 0) {
        const [node, low, high] = stack.pop();
        if (!(low < node.val && node.val < high)) return false;
        // Going left caps the range at this value; going right raises its floor to it.
        // The right child goes on first, so the left child comes off first.
        if (node.right !== null) stack.push([node.right, node.val, high]);
        if (node.left !== null) stack.push([node.left, low, node.val]);
    }
    return true;
}
