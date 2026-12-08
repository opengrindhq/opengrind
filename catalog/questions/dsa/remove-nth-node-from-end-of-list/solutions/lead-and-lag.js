/**
 * @param {ListNode} head
 * @param {number} n
 * @return {ListNode}
 */
function removeNthFromEnd(head, n) {
    const dummy = new ListNode(0);
    dummy.next = head;
    let lead = dummy;
    let lag = dummy;
    for (let i = 0; i <= n; i++) {
        lead = lead.next;
    }
    while (lead !== null) {
        lead = lead.next;
        lag = lag.next;
    }
    lag.next = lag.next.next;
    return dummy.next;
}
