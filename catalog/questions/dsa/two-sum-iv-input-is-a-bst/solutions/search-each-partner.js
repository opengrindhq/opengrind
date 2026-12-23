/**
 * @param {TreeNode} root
 * @param {number} k
 * @return {boolean}
 */
function findTarget(root, k) {
    const pending = root ? [root] : [];
    while (pending.length > 0) {
        const node = pending.pop();
        const partner = k - node.val;
        if (partner !== node.val) {
            let cur = root;
            while (cur && cur.val !== partner) {
                cur = partner < cur.val ? cur.left : cur.right;
            }
            if (cur) {
                return true;
            }
        }
        if (node.left) {
            pending.push(node.left);
        }
        if (node.right) {
            pending.push(node.right);
        }
    }
    return false;
}
