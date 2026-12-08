def pair_sum(head: ListNode) -> int:
    # Wrong on purpose: the second half starts one node too late, so the middle pair is never summed.
    slow = fast = head
    while fast and fast.next:
        slow = slow.next
        fast = fast.next.next
    slow = slow.next
    prev = None
    while slow:
        slow.next, prev, slow = prev, slow, slow.next
    best = 0
    first, second = head, prev
    while second:
        best = max(best, first.val + second.val)
        first, second = first.next, second.next
    return best
