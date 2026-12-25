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
        const start = stack.pop();
        if (start == null) continue;
        if (matches(head, start)) return true;
        stack.push(start.left, start.right);
    }
    return false;
}
