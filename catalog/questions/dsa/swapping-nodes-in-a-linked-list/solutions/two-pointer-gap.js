function swapNodes(head, k) {
    let first = head;
    for (let i = 1; i < k; i++) {
        first = first.next;
    }
    // The second node starts at the head. The scout runs ahead to the last node, and second moves with it.
    let second = head;
    let scout = first;
    while (scout.next != null) {
        scout = scout.next;
        second = second.next;
    }
    const tmp = first.val;
    first.val = second.val;
    second.val = tmp;
    return head;
}
