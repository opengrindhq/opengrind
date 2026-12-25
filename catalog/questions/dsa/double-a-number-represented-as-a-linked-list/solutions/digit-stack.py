def double_it(head: ListNode) -> ListNode:
    digits = []
    node = head
    while node is not None:
        digits.append(node.val)
        node = node.next
    carry = 0
    result = None
    # Walk from the last digit to the first, so each carry lands on the digit before it.
    for digit in reversed(digits):
        total = 2 * digit + carry
        carry = total // 10
        result = ListNode(total % 10, result)
    if carry:
        result = ListNode(carry, result)
    return result
