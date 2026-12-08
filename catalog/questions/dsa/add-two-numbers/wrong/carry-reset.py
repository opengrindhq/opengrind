def add_two_numbers(l1, l2):
    # Wrong on purpose: the carry from one digit never reaches the next; only the last pair's carry is kept.
    dummy = ListNode()
    tail = dummy
    total = 0
    while l1 or l2:
        total = (l1.val if l1 else 0) + (l2.val if l2 else 0)
        l1 = l1.next if l1 else None
        l2 = l2.next if l2 else None
        tail.next = ListNode(total % 10)
        tail = tail.next
    if total >= 10:
        tail.next = ListNode(1)
    return dummy.next
