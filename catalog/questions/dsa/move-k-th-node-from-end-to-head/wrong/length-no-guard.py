def move_kth_from_end(head, k):
    # Wrong on purpose: counts the length, then walks to the node before the target without handling k equal to the length.
    n = 0
    node = head
    while node is not None:
        n += 1
        node = node.next
    prev = head
    for _ in range(n - k - 1):
        prev = prev.next
    target = prev.next
    prev.next = target.next
    target.next = head
    return target
