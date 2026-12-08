def double_it(head: ListNode) -> ListNode:
    digits = []
    node = head
    while node is not None:
        digits.append(node.val)
        node = node.next
    result = None
    carry = 0
    for digit in reversed(digits):
        total = 2 * digit + carry
        result = ListNode(total % 10, result)
        carry = total // 10
    # Wrong on purpose: the carry left after the first digit is never written down.
    return result
