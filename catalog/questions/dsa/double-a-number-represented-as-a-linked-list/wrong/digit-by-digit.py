def double_it(head: ListNode) -> ListNode:
    digits = []
    node = head
    while node is not None:
        digits.append(node.val)
        node = node.next
    result = None
    # Wrong on purpose: doubles each digit alone and keeps only its ones digit, so carries are lost.
    for digit in reversed(digits):
        result = ListNode((2 * digit) % 10, result)
    return result
