/**
 * @param {ListNode} head
 * @param {number} left
 * @param {number} right
 * @return {ListNode}
 */
function reverseBetween(head, left, right) {
    const dummy = new ListNode(0);
    dummy.next = head;
    let before = dummy;
    for (let i = 1; i < left; i++) {
        before = before.next;
    }
    const current = before.next;
    // Pull each node after the range's first node to the front of the range, one at a time.
    const lifts = right - left;
    for (let i = 0; i < lifts; i++) {
        const following = current.next;
        current.next = following.next;
        following.next = before.next;
        before.next = following;
    }
    return dummy.next;
}
