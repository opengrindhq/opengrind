def remove_nth_from_end(head, n):
    dummy = ListNode(0)
    dummy.next = head
    nodes = []
    cur = dummy
    while cur is not None:
        nodes.append(cur)
        cur = cur.next
    before = nodes[-(n + 1)]
    before.next = before.next.next
    return dummy.next
