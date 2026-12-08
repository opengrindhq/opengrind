def move_kth_from_end(head: ListNode, k: int) -> ListNode:
    lead = head
    for _ in range(k):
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
