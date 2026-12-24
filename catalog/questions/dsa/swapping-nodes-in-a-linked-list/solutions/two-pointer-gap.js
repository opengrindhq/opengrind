function swapNodes(head, k) {
    const gap = k - 1; // the k-th node from the end is this many links before the last node
    let first = head;
    for (let taken = 1; taken <= gap; taken++) {
        first = first.next;
    }
    // scout starts gap links ahead of second. They move together, so the gap never changes.
    let scout = first;
    let second = head;
    while (scout.next !== null) {
        scout = scout.next;
        second = second.next;
    }
    const tmp = first.val;
    first.val = second.val;
    second.val = tmp;
    return head;
}
