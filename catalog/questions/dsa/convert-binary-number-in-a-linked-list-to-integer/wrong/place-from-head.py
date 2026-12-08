def get_decimal_value(head: ListNode) -> int:
    # Wrong on purpose: each bit's place value counts up from the head.
    total = 0
    node = head
    index = 0
    while node is not None:
        total += node.val * (2 ** index)
        index += 1
        node = node.next
    return total
