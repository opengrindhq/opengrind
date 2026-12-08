function partition(head, x) {
    let smallHead = null, smallTail = null;
    let largeHead = null, largeTail = null;
    let node = head;
    while (node) {
        const nxt = node.next;
        if (node.val < x) {
            if (!smallTail) smallHead = node;
            else smallTail.next = node;
            smallTail = node;
        } else {
            if (!largeTail) largeHead = node;
            else largeTail.next = node;
            largeTail = node;
        }
        node = nxt;
    }
    // The last node of the large chain must not point back into the small chain.
    if (largeTail) largeTail.next = null;
    if (!smallTail) return largeHead;
    smallTail.next = largeHead;
    return smallHead;
}
