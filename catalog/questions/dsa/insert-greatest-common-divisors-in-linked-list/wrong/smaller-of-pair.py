def insert_greatest_common_divisors(head: ListNode) -> ListNode:
    # Wrong on purpose: the smaller of the two neighbouring values is inserted between them.
    node = head
    while node and node.next:
        nxt = node.next
        node.next = ListNode(min(node.val, nxt.val), nxt)
        node = nxt
    return head
