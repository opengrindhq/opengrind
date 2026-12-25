/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function leftSideView(root) {
    const result = [];
    const visit = (node, depth) => {
        if (!node) return;
        // result holds one value for each depth met so far, so the two are equal only at a new depth.
        if (depth === result.length) result.push(node.val);
        const below = depth + 1;
        visit(node.left, below);
        visit(node.right, below);
    };
    visit(root, 0);
    return result;
}
