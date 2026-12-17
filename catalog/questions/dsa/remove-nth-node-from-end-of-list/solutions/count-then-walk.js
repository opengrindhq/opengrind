/**
 * @param {ListNode} head
 * @param {number} n
 * @return {ListNode}
 */
function removeNthFromEnd(head, n) {
    const dummy = new ListNode(0, head); // stands in front, so the first node has a node before it too
    let length = 0;
    let cur = head;
    while (cur !== null) {
        length++;
        cur = cur.next;
    }
    const steps = length - n; // from dummy, this many links lead to the node before the target
    let before = dummy;
    for (let step = 1; step <= steps; step++) {
        before = before.next;
    }
    before.next = before.next.next;
    return dummy.next;
}
