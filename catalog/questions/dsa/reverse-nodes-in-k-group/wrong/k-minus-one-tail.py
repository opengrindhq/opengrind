def reverse_k_group(head, k):
    # Wrong on purpose: the block-count bound is one short, so a tail of k - 1 nodes gets reversed.
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    for start in range(0, len(values) - k + 2, k):
        values[start:start + k] = values[start:start + k][::-1]
    dummy = ListNode(0, None)
    tail = dummy
    for v in values:
        tail.next = ListNode(v, None)
        tail = tail.next
    return dummy.next
