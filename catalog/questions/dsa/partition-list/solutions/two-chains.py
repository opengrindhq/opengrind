def partition(head, x):
    small_head = small_tail = None
    large_head = large_tail = None
    node = head
    while node is not None:
        nxt = node.next
        if node.val < x:
            if small_tail is None:
                small_head = node
            else:
                small_tail.next = node
            small_tail = node
        else:
            if large_tail is None:
                large_head = node
            else:
                large_tail.next = node
            large_tail = node
        node = nxt
    # The last node of the large chain must not point back into the small chain.
    if large_tail is not None:
        large_tail.next = None
    if small_tail is None:
        return large_head
    small_tail.next = large_head
    return small_head
