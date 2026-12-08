function insertSumEveryK(head, k) {
    let node = head;
    let last = null;
    let total = 0, count = 0;
    while (node) {
        const nxt = node.next;
        total += node.val;
        count++;
        last = node;
        if (count === k) {
            node.next = new ListNode(total, nxt);
            total = 0;
            count = 0;
        }
        node = nxt;
    }
    if (count > 0) last.next = new ListNode(total, null);
    return head;
}
