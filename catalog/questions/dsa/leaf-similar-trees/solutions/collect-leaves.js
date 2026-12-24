/**
 * @param {TreeNode} root1
 * @param {TreeNode} root2
 * @return {boolean}
 */
function leafSimilar(root1, root2) {
    const leaves1 = leafValues(root1);
    const leaves2 = leafValues(root2);
    return leaves1.length === leaves2.length && leaves1.every((v, i) => v === leaves2[i]);
}

// Leaves from left to right, using an explicit stack (right child pushed first).
function leafValues(root) {
    const leaves = [];
    const stack = root !== null ? [root] : [];
    while (stack.length > 0) {
        const node = stack.pop();
        if (node.left === null && node.right === null) {
            leaves.push(node.val);
            continue;
        }
        if (node.right !== null) stack.push(node.right);
        if (node.left !== null) stack.push(node.left);
    }
    return leaves;
}
