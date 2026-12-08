function moveKthFromEnd(head, k) {
    let lead = head;
    for (let i = 0; i < k; i++) lead = lead.next;
    let prev = null;
    let trail = head;
    while (lead !== null) {
        lead = lead.next;
        prev = trail;
        trail = trail.next;
    }
    if (prev === null) return head;
    prev.next = trail.next;
    trail.next = head;
    return trail;
}
