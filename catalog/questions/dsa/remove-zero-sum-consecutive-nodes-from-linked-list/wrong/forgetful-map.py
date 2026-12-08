def remove_zero_sum_sublists(head: ListNode) -> ListNode:
    # Wrong on purpose: running sums of cut nodes stay in the map.
    dummy = ListNode(0, head)
    seen = {0: dummy}
    total = 0
    node = head
    while node is not None:
        total += node.val
        if total in seen:
            seen[total].next = node.next
        else:
            seen[total] = node
        node = node.next
    return dummy.next
