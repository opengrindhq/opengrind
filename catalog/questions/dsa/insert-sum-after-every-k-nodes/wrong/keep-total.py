def insert_sum_every_k(head, k):
    # Wrong on purpose: the count restarts after each inserted node, but the running total does not.
    node = head
    last = None
    total = 0
    count = 0
    while node is not None:
        nxt = node.next
        total += node.val
        count += 1
        last = node
        if count == k:
            node.next = ListNode(total, nxt)
            count = 0
        node = nxt
    if count > 0:
        last.next = ListNode(total, None)
    return head
