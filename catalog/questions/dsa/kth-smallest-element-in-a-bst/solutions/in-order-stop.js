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
        const current = pending.pop();
        seen++;
        if (seen === k) return current.val;
        node = current.right;
    }
    return -1;
}
