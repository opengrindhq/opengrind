def get_decimal_value(head: ListNode) -> int:
    length = 0
    node = head
    while node is not None:
        length += 1
        node = node.next
    value = 0
    after = length
    node = head
    while node is not None:
        after -= 1  # how many nodes come after this one
        place = 2 ** after
        bit = node.val
        adds = bit * place
        value += adds
        node = node.next
    return value
