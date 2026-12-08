def get_decimal_value(head: ListNode) -> int:
    # Wrong on purpose: stops reading at the first zero.
    value = 0
    node = head
    while node is not None and node.val == 1:
        value = value * 2 + 1
        node = node.next
    return value
