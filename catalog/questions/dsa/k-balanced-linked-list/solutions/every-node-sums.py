def is_k_balanced(head, k):
    values = []
    node = head
    while node:
        values.append(node.val)
        node = node.next
    for i in range(len(values)):
        before = sum(values[:i])
        after = sum(values[i + 1:])
        if abs(before - after) > k:
            return False
    return True
