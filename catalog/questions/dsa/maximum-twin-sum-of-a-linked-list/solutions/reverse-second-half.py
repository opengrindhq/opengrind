def pair_sum(head: ListNode) -> int:
    # A slow pointer stops at the start of the second half when the fast pointer reaches the end.
    slow = fast = head
    while fast and fast.next:
        slow = slow.next
        fast = fast.next.next
    # Reverse the second half in place.
    prev = None
    node = slow
    while node:
        nxt = node.next  # save the rest of the list before turning the link
        node.next = prev
        prev = node
        node = nxt
    # Walk the first half and the reversed second half together.
    best = 0
    first, second = head, prev
    while second:
        pair = first.val + second.val
        best = max(best, pair)
        first, second = first.next, second.next
    return best
