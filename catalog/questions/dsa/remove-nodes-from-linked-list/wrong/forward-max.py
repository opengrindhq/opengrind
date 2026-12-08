def remove_nodes(head):
    # Wrong on purpose: keep each node that is at least as big as every node before it.
    dummy = ListNode(0)
    prev = dummy
    best = 0
    cur = head
    while cur is not None:
        nxt = cur.next
        if cur.val >= best:
            best = cur.val
            prev.next = cur
            prev = cur
        cur = nxt
    prev.next = None
    return dummy.next
