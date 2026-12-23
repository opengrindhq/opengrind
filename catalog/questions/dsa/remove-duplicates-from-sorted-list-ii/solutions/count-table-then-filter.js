/**
 * @param {ListNode} head
 * @return {ListNode}
 */
function deleteDuplicates(head) {
    const counts = new Map();
    let node = head;
    while (node !== null) {
        counts.set(node.val, (counts.get(node.val) ?? 0) + 1);
        node = node.next;
    }

    const dummy = { val: 0, next: head };
    let prev = dummy;
    node = head;
    while (node !== null) {
        const count = counts.get(node.val);
        if (count > 1) {
            prev.next = node.next;
        } else {
            prev = node;
        }
        node = node.next;
    }
    return dummy.next;
}
