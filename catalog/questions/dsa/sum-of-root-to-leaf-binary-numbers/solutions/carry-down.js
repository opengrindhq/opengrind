/**
 * @param {TreeNode} root
 * @return {number}
 */
function sumRootToLeaf(root) {
    const walk = (node, soFar) => {
        if (!node) return 0;
        soFar = soFar * 2 + node.val;
        if (!node.left && !node.right) return soFar;
        return walk(node.left, soFar) + walk(node.right, soFar);
    };
    return walk(root, 0);
}
