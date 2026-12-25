def remove_zero_sum_sublists(head: ListNode) -> ListNode:
    dummy = ListNode(0, head)
    last = {}
    total = 0
    node = dummy
    while node is not None:
        total += node.val
        last[total] = node
        node = node.next
    total = 0
    node = dummy
    while node is not None:
        total += node.val
        # The values after this node, up to last_node, add up to zero.
        last_node = last[total]
        node.next = last_node.next
        node = node.next
    return dummy.next
