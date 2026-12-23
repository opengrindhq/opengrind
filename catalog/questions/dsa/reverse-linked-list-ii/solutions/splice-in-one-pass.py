def reverse_between(head, left, right):
    dummy = ListNode(0)
    dummy.next = head
    before = dummy
    for _ in range(left - 1):
        before = before.next
    current = before.next
    # Pull each node after the range's first node to the front of the range, one at a time.
    lifts = right - left
    for _ in range(lifts):
        following = current.next
        current.next = following.next
        following.next = before.next
        before.next = following
    return dummy.next
