def remove_nth_from_end(head, n):
    dummy = ListNode(0, head)  # stands in front, so the first node has a node before it too
    nodes = []
    cur = dummy
    while cur is not None:
        nodes.append(cur)
        cur = cur.next
    back = n + 1  # the node before the target is one place further back than the target
    before = nodes[-back]
    before.next = before.next.next
    return dummy.next
