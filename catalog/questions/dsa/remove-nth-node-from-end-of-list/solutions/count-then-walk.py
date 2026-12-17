def remove_nth_from_end(head, n):
    dummy = ListNode(0, head)  # stands in front, so the first node has a node before it too
    length = 0
    cur = head
    while cur is not None:
        length += 1
        cur = cur.next
    steps = length - n  # from dummy, this many links lead to the node before the target
    before = dummy
    for step in range(1, steps + 1):
        before = before.next
    before.next = before.next.next
    return dummy.next
