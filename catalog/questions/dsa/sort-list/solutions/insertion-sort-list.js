function sortList(head) {
    const dummy = { next: null };
    let node = head;
    while (node) {
        const following = node.next;
        let previous = dummy;
        while (previous.next && previous.next.val <= node.val) {
            previous = previous.next;
        }
        node.next = previous.next;
        previous.next = node;
        node = following;
    }
    return dummy.next;
}
