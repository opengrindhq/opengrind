/**
 * @param {ListNode} head
 * @param {number} n
 * @return {ListNode}
 */
function removeNthFromEnd(head, n) {
    const dummy = new ListNode(0, head); // stands in front, so the first node has a node before it too
    const nodes = [];
    let cur = dummy;
    while (cur !== null) {
        nodes.push(cur);
        cur = cur.next;
    }
    const back = n + 1; // the node before the target is one place further back than the target
    const before = nodes[nodes.length - back];
    before.next = before.next.next;
    return dummy.next;
}
