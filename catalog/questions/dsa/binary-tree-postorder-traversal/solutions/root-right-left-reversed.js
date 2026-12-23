/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function postorderTraversal(root) {
    const mirrored = [];
    const stack = root !== null ? [root] : [];
    while (stack.length > 0) {
        const node = stack.pop();
        mirrored.push(node.val);
        if (node.left !== null) stack.push(node.left);
        if (node.right !== null) stack.push(node.right);
    }
    const result = [...mirrored].reverse();
    return result;
}
