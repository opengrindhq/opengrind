def double_it(head: ListNode) -> ListNode:
    def reverse(node: ListNode) -> ListNode:
        prev = None
        while node is not None:
            node.next, prev, node = prev, node, node.next
        return prev

    head = reverse(head)
    carry = 0
    last = None
    node = head
    while node is not None:
        total = 2 * node.val + carry
        node.val = total % 10
        carry = total // 10
        last = node
        node = node.next
    if carry:
        last.next = ListNode(carry, None)
    return reverse(head)
