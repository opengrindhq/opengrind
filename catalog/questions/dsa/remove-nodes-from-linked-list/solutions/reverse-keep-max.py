def remove_nodes(head):
    # Reverse the list, so the walk starts at the end.
    prev = None
    while head is not None:
        nxt = head.next
        head.next = prev
        prev = head
        head = nxt
    # Walk from the end, keeping each node that is at least the largest value seen so far.
    kept = None
    best = 0
    while prev is not None:
        nxt = prev.next
        if prev.val >= best:
            best = prev.val
            prev.next = kept
            kept = prev
        prev = nxt
    return kept
