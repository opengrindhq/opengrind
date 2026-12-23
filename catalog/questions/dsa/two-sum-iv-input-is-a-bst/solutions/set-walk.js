/**
 * @param {TreeNode} root
 * @param {number} k
 * @return {boolean}
 */
function findTarget(root, k) {
    const seen = new Set();
    const pending = root ? [root] : [];
    while (pending.length > 0) {
        const node = pending.pop();
        const partner = k - node.val;
        if (seen.has(partner)) {
            return true;
        }
        seen.add(node.val);
        if (node.left) {
            pending.push(node.left);
        }
        if (node.right) {
            pending.push(node.right);
        }
    }
    return false;
}
