function reverseAlternateK(head, k) {
    const dummy = new ListNode(0, head);
    let tail = dummy;
    let node = head;
    while (node) {
        const blockFirst = node;
        let prev = null;
        let count = 0;
        while (node && count < k) {
            const nxt = node.next;
            node.next = prev;
            prev = node;
            node = nxt;
            count++;
        }
        tail.next = prev;
        blockFirst.next = node;
        tail = blockFirst;
        count = 0;
        while (node && count < k) {
            tail = node;
            node = node.next;
            count++;
        }
    }
    return dummy.next;
}
