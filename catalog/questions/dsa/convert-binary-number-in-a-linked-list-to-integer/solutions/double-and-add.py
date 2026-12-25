def get_decimal_value(head: ListNode) -> int:
    value = 0
    node = head
    while node is not None:
        bit = node.val
        doubled = value * 2  # every bit read so far moves one place left
        value = doubled + bit
        node = node.next
    return value
