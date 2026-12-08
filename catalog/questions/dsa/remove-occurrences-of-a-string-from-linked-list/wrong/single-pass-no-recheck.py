def remove_occurrences(head, pattern):
    # Wrong on purpose: one right-to-left pass that never rechecks letters joined by a removal.
    vals = []
    node = head
    while node is not None:
        vals.append(node.val)
        node = node.next
    k = len(pattern)
    target = list(pattern)
    kept = []
    i = len(vals) - 1
    while i >= 0:
        if i - k + 1 >= 0 and vals[i - k + 1:i + 1] == target:
            i -= k
        else:
            kept.append(vals[i])
            i -= 1
    result = None
    for ch in kept:
        result = ListNode(ch, result)
    return result
