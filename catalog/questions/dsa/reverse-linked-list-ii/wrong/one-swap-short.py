def reverse_between(head, left, right):
    # Wrong on purpose: one swap short, so the last node of the range keeps its place.
    dummy = ListNode(0)
    dummy.next = head
    before = dummy
    for _ in range(left - 1):
        before = before.next
    current = before.next
    for _ in range(right - left - 1):
        following = current.next
        current.next = following.next
        following.next = before.next
        before.next = following
    return dummy.next
