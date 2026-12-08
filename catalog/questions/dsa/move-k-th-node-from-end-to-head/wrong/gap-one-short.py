def move_kth_from_end(head, k):
    # Wrong on purpose: the leading pointer starts one node too close.
    lead = head
    for _ in range(k - 1):
        lead = lead.next
    prev = None
    trail = head
    while lead is not None:
        lead = lead.next
        prev = trail
        trail = trail.next
    if prev is None:
        return head
    prev.next = trail.next
    trail.next = head
    return trail
