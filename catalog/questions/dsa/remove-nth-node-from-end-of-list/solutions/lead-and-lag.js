/**
 * @param {ListNode} head
 * @param {number} n
 * @return {ListNode}
 */
function removeNthFromEnd(head, n) {
    const dummy = new ListNode(0, head); // stands in front, so the first node has a node before it too
    let lag = dummy;
    let lead = dummy;
    for (let gap = 1; gap <= n + 1; gap++) { // gap is how many links lead is ahead of lag
        lead = lead.next;
    }
    while (lead !== null) { // both move, so the gap stays the same
        lag = lag.next;
        lead = lead.next;
    }
    lag.next = lag.next.next;
    return dummy.next;
}
