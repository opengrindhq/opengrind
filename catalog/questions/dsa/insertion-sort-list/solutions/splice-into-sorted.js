/**
 * @param {ListNode} head
 * @return {ListNode}
 */
function insertionSortList(head) {
    const dummy = new ListNode(0, null);
    let cur = head;
    while (cur != null) {
        const next = cur.next;
        let prev = dummy;
        while (prev.next != null && prev.next.val < cur.val) {
            prev = prev.next;
        }
        cur.next = prev.next;
        prev.next = cur;
        cur = next;
    }
    return dummy.next;
}
