def is_palindrome(head: ListNode | None) -> bool:
    # Wrong on purpose: compares the first half with the second half read forwards.
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    half = len(values) // 2
    return values[:half] == values[len(values) - half:]
