def reverse_k_group(head, k):
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    # Stop at the last start with k values from it to the end: a short block is never turned.
    for start in range(0, len(values) - k + 1, k):
        end = start + k
        values[start:end] = values[start:end][::-1]
    dummy = ListNode(0, None)
    tail = dummy
    for value in values:
        tail.next = ListNode(value, None)
        tail = tail.next
    return dummy.next
