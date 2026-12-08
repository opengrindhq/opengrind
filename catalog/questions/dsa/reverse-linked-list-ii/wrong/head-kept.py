def reverse_between(head, left, right):
    # Wrong on purpose: reverses the range correctly, but hands back the original head even when it moved.
    dummy = ListNode(0)
    dummy.next = head
    before = dummy
    for _ in range(left - 1):
        before = before.next
    current = before.next
    for _ in range(right - left):
        following = current.next
        current.next = following.next
        following.next = before.next
        before.next = following
    return head
