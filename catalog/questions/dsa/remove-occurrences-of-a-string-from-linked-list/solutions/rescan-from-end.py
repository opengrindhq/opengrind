def remove_occurrences(head, pattern):
    vals = []
    node = head
    while node is not None:
        vals.append(node.val)
        node = node.next
    k = len(pattern)
    target = list(pattern)
    while True:
        found = -1
        for i in range(len(vals) - k, -1, -1):
            if vals[i:i + k] == target:
                found = i
                break
        if found < 0:
            break
        del vals[found:found + k]
    result = None
    for ch in reversed(vals):
        result = ListNode(ch, result)
    return result
