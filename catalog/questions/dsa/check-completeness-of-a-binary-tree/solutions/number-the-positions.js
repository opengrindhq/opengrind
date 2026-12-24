/**
 * @param {TreeNode} root
 * @return {boolean}
 */
function isCompleteTree(root) {
    // Number the nodes as a heap would: the root is 1, and a node's children are 2p and 2p + 1.
    const count = (node) => (node ? 1 + count(node.left) + count(node.right) : 0);
    const total = count(root);

    // A tree is complete exactly when every node's number is at most the total.
    const fits = (node, number) => {
        if (!node) return true;
        if (number > total) return false;
        return fits(node.left, 2 * number) && fits(node.right, 2 * number + 1);
    };
    return fits(root, 1);
}
