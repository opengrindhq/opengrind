def add_two_numbers(l1, l2):
    # Wrong on purpose: stops when both lists run out, so a carry left after the last digit is lost.
    dummy = ListNode()
    tail = dummy
    carry = 0
    while l1 or l2:
        total = carry
        if l1:
            total += l1.val
            l1 = l1.next
        if l2:
            total += l2.val
            l2 = l2.next
        carry, digit = divmod(total, 10)
        tail.next = ListNode(digit)
        tail = tail.next
    return dummy.next
