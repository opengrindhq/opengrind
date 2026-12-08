def merge_nodes(head: ListNode) -> ListNode:
    # Wrong on purpose: the running total is never reset after a group.
    sums = []
    total = 0
    cur = head.next
    while cur is not None:
        if cur.val == 0:
            sums.append(total)
        else:
            total += cur.val
        cur = cur.next
    dummy = ListNode(0, None)
    tail = dummy
    for s in sums:
        tail.next = ListNode(s, None)
        tail = tail.next
    return dummy.next
