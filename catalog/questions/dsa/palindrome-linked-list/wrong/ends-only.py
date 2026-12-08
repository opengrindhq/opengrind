def is_palindrome(head: ListNode | None) -> bool:
    # Wrong on purpose: compares only the first and the last values.
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    return values[0] == values[-1]
