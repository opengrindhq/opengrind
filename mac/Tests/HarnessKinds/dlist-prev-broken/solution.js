function reverse(head) {
    let last = null;
    while (head) {
        const after = head.next;
        head.next = last;

        last = head;
        head = after;
    }
    return last;
}
