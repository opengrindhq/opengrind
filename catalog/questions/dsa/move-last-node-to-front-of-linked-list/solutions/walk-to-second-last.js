function moveLastToFront(head) {
    if (!head || !head.next) return head;
    let prev = head;
    while (prev.next.next) prev = prev.next;
    const last = prev.next;
    prev.next = null;
    last.next = head;
    return last;
}
