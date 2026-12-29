def move_kth_from_end(head: ListNode, k: int) -> ListNode:
    trail = head
    prev = None  # the node before trail: the first node has none
    lead = head
    for gap in range(1, k + 1):  # gap is how many links lead is ahead of trail
        lead = lead.next
    while lead is not None:  # all three move, so the gap stays the same
        prev = trail
        trail = trail.next
        lead = lead.next
    if prev is None:  # trail never moved: the k-th node from the end is already first
        return head
    prev.next = trail.next
    trail.next = head
    head = trail
    return head
