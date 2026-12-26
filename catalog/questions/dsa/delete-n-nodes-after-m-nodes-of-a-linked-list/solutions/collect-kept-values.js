/**
 * @param {ListNode} head
 * @param {number} m
 * @param {number} n
 * @return {ListNode}
 */
function deleteNodes(head, m, n) {
    const kept = [];
    let node = head;
    while (node) {
        for (let i = 0; i < m && node; i++) {
            kept.push(node.val);
            node = node.next;
        }
        for (let i = 0; i < n && node; i++) {
            node = node.next;
        }
    }
    const dummy = new ListNode();
    let tail = dummy;
    for (const value of kept) {
        tail.next = new ListNode(value);
        tail = tail.next;
    }
    return dummy.next;
}
