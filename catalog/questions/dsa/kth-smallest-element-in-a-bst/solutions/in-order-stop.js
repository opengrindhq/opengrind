/**
 * @param {TreeNode} root
 * @param {number} k
 * @return {number}
 */
function kthSmallest(root, k) {
    const pending = [];
    let node = root;
    let seen = 0;
    while (pending.length > 0 || node !== null) {
        while (node !== null) {
            pending.push(node);
            node = node.left;
        }
        node = pending.pop();
        seen++;
        if (seen === k) return node.val;
        node = node.right;
    }
    return -1;
}
