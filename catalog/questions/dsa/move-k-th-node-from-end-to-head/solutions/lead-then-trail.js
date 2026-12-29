function moveKthFromEnd(head, k) {
    let trail = head;
    let prev = null;  // the node before trail: the first node has none
    let lead = head;
    for (let gap = 1; gap <= k; gap++) lead = lead.next;  // gap is how many links lead is ahead of trail
    while (lead !== null) {  // all three move, so the gap stays the same
        prev = trail;
        trail = trail.next;
        lead = lead.next;
    }
    if (prev === null) return head;  // trail never moved: the k-th node from the end is already first
    prev.next = trail.next;
    trail.next = head;
    head = trail;
    return head;
}
