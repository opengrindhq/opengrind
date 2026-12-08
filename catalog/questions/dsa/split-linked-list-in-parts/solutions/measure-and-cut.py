def split_list_to_parts(head, k):
    length = 0
    node = head
    while node is not None:
        length += 1
        node = node.next
    base, extra = divmod(length, k)
    parts = []
    node = head
    for i in range(k):
        size = base + (1 if i < extra else 0)
        if size == 0:
            parts.append(None)
            continue
        part = node
        for _ in range(size - 1):
            node = node.next
        # Cut the list after this part's last node and continue from the next one.
        following = node.next
        node.next = None
        node = following
        parts.append(part)
    return parts
