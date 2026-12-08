def remove_occurrences(head, pattern):
    vals = []
    node = head
    while node is not None:
        vals.append(node.val)
        node = node.next
    k = len(pattern)
    kept = []
    for v in reversed(vals):
        kept.append(v)
        if len(kept) >= k and kept[-k:][::-1] == pattern:
            del kept[-k:]
    result = None
    for v in kept:
        result = ListNode(v, result)
    return result
