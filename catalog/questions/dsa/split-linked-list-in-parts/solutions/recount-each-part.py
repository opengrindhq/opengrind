def split_list_to_parts(head, k):
    parts = []
    node = head
    for i in range(k):
        # Count what is left, then take its rounded-up share over the parts still to cut.
        remaining = 0
        probe = node
        while probe is not None:
            remaining += 1
            probe = probe.next
        size = -(-remaining // (k - i))
        if size == 0:
            parts.append(None)
            continue
        part = node
        for _ in range(size - 1):
            node = node.next
        following = node.next
        node.next = None
        node = following
        parts.append(part)
    return parts
