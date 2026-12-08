def move_kth_from_end(head, k):
    # Wrong on purpose: forgets that the target can be the head, so prev stays None and the relink crashes.
    lead = head
    for _ in range(k):
        lead = lead.next
    prev = None
    trail = head
    while lead is not None:
        lead = lead.next
        prev = trail
        trail = trail.next
    prev.next = trail.next
    trail.next = head
    return trail
