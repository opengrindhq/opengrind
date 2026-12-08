/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function rightSideView(root) {
    const result = [];
    const collect = (node, depth) => {
        if (!node) return;
        if (depth === result.length) result.push(node.val);
        collect(node.right, depth + 1);
        collect(node.left, depth + 1);
    };
    collect(root, 0);
    return result;
}
