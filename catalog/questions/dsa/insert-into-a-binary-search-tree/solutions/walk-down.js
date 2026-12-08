/**
 * @param {TreeNode} root
 * @param {number} val
 * @return {TreeNode}
 */
function insertIntoBST(root, val) {
    if (root == null) return new TreeNode(val, null, null);
    let node = root;
    while (true) {
        if (val < node.val) {
            if (node.left == null) {
                node.left = new TreeNode(val, null, null);
                return root;
            }
            node = node.left;
        } else {
            if (node.right == null) {
                node.right = new TreeNode(val, null, null);
                return root;
            }
            node = node.right;
        }
    }
}
