/**
 * @param {ListNode} head
 * @return {ListNode}
 */
function deleteDuplicates(head) {
    const dummy = { val: 0, next: head };
    let prev = dummy;
    let node = head;
    while (node !== null) {
        if (node.next !== null && node.next.val === node.val) {
            // Step past the whole run of equal values, so none of its copies is kept.
            const value = node.val;
            while (node !== null && node.val === value) {
                node = node.next;
            }
            prev.next = node;
        } else {
            prev = node;
            node = node.next;
        }
    }
    return dummy.next;
}
