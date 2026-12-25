def double_it(head: ListNode) -> ListNode:
    def reverse(node: ListNode) -> ListNode:
        prev = None
        while node is not None:
            node.next, prev, node = prev, node, node.next
        return prev

    head = reverse(head)
    last = None
    node = head
    carry = 0
    while node is not None:
        digit = node.val
        total = 2 * digit + carry
        node.val = total % 10
        carry = total // 10
        last = node
        node = node.next
    if carry:
        last.next = extra = ListNode(carry, None)
    return reverse(head)
