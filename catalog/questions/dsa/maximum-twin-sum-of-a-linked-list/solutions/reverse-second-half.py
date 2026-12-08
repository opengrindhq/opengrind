def pair_sum(head: ListNode) -> int:
    # A slow pointer stops at the start of the second half when the fast pointer reaches the end.
    slow = fast = head
    while fast and fast.next:
        slow = slow.next
        fast = fast.next.next
    # Reverse the second half in place.
    prev = None
    while slow:
        slow.next, prev, slow = prev, slow, slow.next
    # Walk the first half and the reversed second half together.
    best = 0
    first, second = head, prev
    while second:
        best = max(best, first.val + second.val)
        first, second = first.next, second.next
    return best
