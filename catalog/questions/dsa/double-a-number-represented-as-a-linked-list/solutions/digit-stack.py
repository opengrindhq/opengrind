def double_it(head: ListNode) -> ListNode:
    digits = []
    node = head
    while node is not None:
        digits.append(node.val)
        node = node.next
    result = None
    carry = 0
    # Walk from the last digit to the first, so each carry lands on the digit before it.
    for digit in reversed(digits):
        total = 2 * digit + carry
        result = ListNode(total % 10, result)
        carry = total // 10
    if carry:
        result = ListNode(carry, result)
    return result
