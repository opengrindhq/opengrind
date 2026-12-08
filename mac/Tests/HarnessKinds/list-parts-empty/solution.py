def split_parts(head, k):
    n, node = 0, head
    while node:
        n, node = n + 1, node.next
    size, extra = divmod(n, k)
    parts, node = [], head
    for i in range(k):
        length = size + (1 if i < extra else 0)
        parts.append(node if length else None)
        for _ in range(length - 1):
            node = node.next
        if length:
            node.next, node = None, node.next
    return parts
