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
        # Everything between this node and the last node with the same running sum adds up to zero.
        node.next = last[total].next
        node = node.next
    return dummy.next
