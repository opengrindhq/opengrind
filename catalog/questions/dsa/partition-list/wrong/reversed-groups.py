def partition(head, x):
    # Wrong on purpose: each node goes to the front of its group, which reverses the group.
    small = None
    large = None
    node = head
    while node is not None:
        nxt = node.next
        if node.val < x:
            node.next = small
            small = node
        else:
            node.next = large
            large = node
        node = nxt
    if small is None:
        return large
    tail = small
    while tail.next is not None:
        tail = tail.next
    tail.next = large
    return small
