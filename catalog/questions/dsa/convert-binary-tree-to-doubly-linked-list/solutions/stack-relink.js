/**
 * @param {Node} root
 * @return {Node}
 */
function treeToDll(root) {
    let head = null, prev = null;
    const stack = [];
    let cur = root;
    while (stack.length > 0 || cur) {
        while (cur) {
            stack.push(cur);
            cur = cur.left;
        }
        cur = stack.pop();
        const nxt = cur.right;
        cur.left = prev;
        if (prev) prev.right = cur;
        else head = cur;
        prev = cur;
        cur = nxt;
    }
    return head;
}
