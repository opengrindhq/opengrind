function reverseAlternate(head) {
    const evenDummy = { val: 0, next: null };
    let evenTail = evenDummy;
    let oddHead = null;
    let node = head;
    let index = 0;
    while (node) {
        const nxt = node.next;
        if (index % 2 === 0) {
            evenTail.next = node;
            evenTail = node;
        } else {
            node.next = oddHead;
            oddHead = node;
        }
        node = nxt;
        index++;
    }
    evenTail.next = oddHead;
    return evenDummy.next;
}
