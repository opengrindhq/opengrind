/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function leftSideView(root) {
    const result = [];
    const record = (node, depth) => {
        if (!node) return;
        if (depth === result.length) result.push(node.val);
        record(node.left, depth + 1);
        record(node.right, depth + 1);
    };
    record(root, 0);
    return result;
}
