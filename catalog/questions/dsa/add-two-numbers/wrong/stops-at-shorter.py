def add_two_numbers(l1, l2):
    # Wrong on purpose: stops as soon as the shorter list ends and drops the rest of the longer one.
    dummy = ListNode()
    tail = dummy
    carry = 0
    while l1 and l2:
        total = l1.val + l2.val + carry
        carry, digit = divmod(total, 10)
        tail.next = ListNode(digit)
        tail = tail.next
        l1 = l1.next
        l2 = l2.next
    if carry:
        tail.next = ListNode(carry)
    return dummy.next
