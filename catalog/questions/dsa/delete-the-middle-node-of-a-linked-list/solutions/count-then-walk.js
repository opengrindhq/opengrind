/**
 * @param {ListNode} head
 * @return {ListNode}
 */
function deleteMiddle(head) {
    let size = 0;
    let node = head;
    while (node !== null) {
        size++;
        node = node.next;
    }
    const middle = Math.floor(size / 2);
    if (middle === 0) { // one node: the middle is the head itself
        return head.next;
    }
    const steps = middle - 1; // from head, this many links lead to the node before the middle
    let prev = head;
    for (let step = 1; step <= steps; step++) {
        prev = prev.next;
    }
    prev.next = prev.next.next;
    return head;
}
