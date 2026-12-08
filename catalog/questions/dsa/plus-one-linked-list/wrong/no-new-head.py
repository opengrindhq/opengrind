def plus_one(head):
    # Wrong on purpose: never adds the leading one, so an all-nines number comes back one digit short.
    dummy = ListNode(0, head)
    last_not_nine = dummy
    node = dummy
    while node is not None:
        if node.val != 9:
            last_not_nine = node
        node = node.next
    last_not_nine.val += 1
    node = last_not_nine.next
    while node is not None:
        node.val = 0
        node = node.next
    return dummy.next
