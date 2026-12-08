function foldAndMerge(head) {
    let count = 0;
    for (let node = head; node; node = node.next) count++;
    const half = Math.floor(count / 2);
    let prev = null;
    let cur = head;
    for (let i = 0; i < half; i++) {
        const nxt = cur.next;
        cur.next = prev;
        prev = cur;
        cur = nxt;
    }
    const dummy = new ListNode(0, null);
    let tail = dummy;
    let first = prev, second = cur;
    while (first && second) {
        tail.next = new ListNode(first.val * second.val, null);
        tail = tail.next;
        first = first.next;
        second = second.next;
    }
    return dummy.next;
}
