def split_list_to_parts(head, k):
    # Wrong on purpose: every part gets the rounded-down share, and the last part takes the leftovers.
    length = 0
    node = head
    while node is not None:
        length += 1
        node = node.next
    size = length // k
    parts = []
    node = head
    remaining = length
    for i in range(k):
        take = size if i < k - 1 else remaining
        remaining -= take
        if take == 0:
            parts.append(None)
            continue
        part = node
        for _ in range(take - 1):
            node = node.next
        following = node.next
        node.next = None
        node = following
        parts.append(part)
    return parts
