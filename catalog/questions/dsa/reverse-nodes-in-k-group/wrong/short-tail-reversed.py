def reverse_k_group(head, k):
    # Wrong on purpose: the short last block is reversed too.
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    for start in range(0, len(values), k):
        values[start:start + k] = values[start:start + k][::-1]
    dummy = ListNode(0, None)
    tail = dummy
    for v in values:
        tail.next = ListNode(v, None)
        tail = tail.next
    return dummy.next
