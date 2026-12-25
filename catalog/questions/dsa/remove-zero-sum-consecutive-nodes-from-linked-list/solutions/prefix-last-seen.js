function removeZeroSumSublists(head) {
    const dummy = new ListNode(0, head);
    const last = new Map();
    let total = 0;
    for (let node = dummy; node != null; node = node.next) {
        total += node.val;
        last.set(total, node);
    }
    total = 0;
    for (let node = dummy; node != null; node = node.next) {
        total += node.val;
        // The values after this node, up to lastNode, add up to zero.
        const lastNode = last.get(total);
        node.next = lastNode.next;
    }
    return dummy.next;
}
