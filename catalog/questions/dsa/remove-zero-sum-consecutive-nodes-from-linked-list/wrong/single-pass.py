def remove_zero_sum_sublists(head: ListNode) -> ListNode:
    # Wrong on purpose: one walk over the list, never checking again after a cut.
    dummy = ListNode(0, head)
    node = dummy
    while node is not None:
        total = 0
        probe = node.next
        while probe is not None:
            total += probe.val
            if total == 0:
                node.next = probe.next
                break
            probe = probe.next
        node = node.next
    return dummy.next
