function splitAlternating(head) {
    const oddHead = head;
    const evenHead = head ? head.next : null;
    let odd = oddHead, even = evenHead;
    while (even && even.next) {
        odd.next = even.next;
        odd = odd.next;
        even.next = odd.next;
        even = even.next;
    }
    if (odd) odd.next = null;
    return [oddHead, evenHead];
}
