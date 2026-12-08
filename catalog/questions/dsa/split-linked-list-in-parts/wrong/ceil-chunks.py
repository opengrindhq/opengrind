def split_list_to_parts(head, k):
    # Wrong on purpose: every part gets the rounded-up share, so the last parts run short.
    length = 0
    node = head
    while node is not None:
        length += 1
        node = node.next
    size = -(-length // k)
    parts = []
    node = head
    for _ in range(k):
        if node is None:
            parts.append(None)
            continue
        part = node
        for _ in range(size - 1):
            if node.next is None:
                break
            node = node.next
        following = node.next
        node.next = None
        node = following
        parts.append(part)
    return parts
