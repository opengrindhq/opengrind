def swap_nodes(head, k):
    # Wrong on purpose: the node k from the end is counted one step too far toward the tail.
    length = 0
    node = head
    while node is not None:
        length += 1
        node = node.next
    first = head
    for _ in range(k - 1):
        first = first.next
    second = head
    for _ in range(length - k + 1):
        second = second.next
    first.val, second.val = second.val, first.val
    return head
