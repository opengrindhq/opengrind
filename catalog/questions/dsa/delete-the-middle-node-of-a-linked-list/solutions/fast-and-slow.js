/**
 * @param {ListNode} head
 * @return {ListNode}
 */
function deleteMiddle(head) {
    let slow = head;
    let fast = head;
    let prev = null;
    while (fast && fast.next) {
        fast = fast.next.next;
        prev = slow;
        slow = slow.next;
    }
    if (prev === null) {
        return head.next;
    }
    prev.next = slow.next;
    return head;
}
