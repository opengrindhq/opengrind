def remove_occurrences(head, pattern):
    # Wrong on purpose: reads the letters from the front instead of from the end.
    vals = []
    node = head
    while node is not None:
        vals.append(node.val)
        node = node.next
    k = len(pattern)
    kept = []
    for ch in vals:
        kept.append(ch)
        if len(kept) >= k and kept[-k:] == list(pattern):
            del kept[-k:]
    result = None
    for ch in reversed(kept):
        result = ListNode(ch, result)
    return result
