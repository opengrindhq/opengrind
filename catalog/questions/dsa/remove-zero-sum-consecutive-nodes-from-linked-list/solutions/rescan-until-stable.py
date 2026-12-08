def remove_zero_sum_sublists(head: ListNode) -> ListNode:
    dummy = ListNode(0, head)
    changed = True
    while changed:
        changed = False
        node = dummy
        while node is not None and not changed:
            total = 0
            probe = node.next
            while probe is not None:
                total += probe.val
                if total == 0:
                    node.next = probe.next
                    changed = True
                    break
                probe = probe.next
            node = node.next
    return dummy.next
