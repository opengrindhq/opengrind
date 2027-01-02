def is_k_balanced(head, k):
    values = []
    node = head
    while node:
        values.append(node.val)
        node = node.next
    for i in range(len(values)):
        # values[i] itself is in neither sum.
        before = sum(values[:i])
        after = sum(values[i + 1:])
        gap = abs(before - after)
        if gap > k:
            return False
    return True
