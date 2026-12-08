/**
 * @param {ListNode} head
 * @param {TreeNode} root
 * @return {boolean}
 */
function isSubPath(head, root) {
    const matches = (cur, node) => {
        if (cur == null) return true;
        if (node == null || node.val !== cur.val) return false;
        return matches(cur.next, node.left) || matches(cur.next, node.right);
    };
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (node == null) continue;
        if (matches(head, node)) return true;
        stack.push(node.left, node.right);
    }
    return false;
}
