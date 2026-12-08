/**
 * @param {ListNode} head
 * @return {ListNode}
 */
function swapPairs(head) {
    const dummy = new ListNode(0);
    dummy.next = head;
    let front = dummy;
    while (front.next && front.next.next) {
        const first = front.next;
        const second = first.next;
        first.next = second.next;
        second.next = first;
        front.next = second;
        front = first;
    }
    return dummy.next;
}
