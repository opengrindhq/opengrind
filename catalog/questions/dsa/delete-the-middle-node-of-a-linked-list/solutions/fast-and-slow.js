/**
 * @param {ListNode} head
 * @return {ListNode}
 */
function deleteMiddle(head) {
    let prev = null; // the node just before slow
    let fast = head;
    let slow = head;
    while (fast && fast.next) {
        fast = fast.next.next;
        prev = slow;
        slow = slow.next;
    }
    if (prev === null) { // one node: the middle is the head itself
        return head.next;
    }
    prev.next = slow.next;
    return head;
}
