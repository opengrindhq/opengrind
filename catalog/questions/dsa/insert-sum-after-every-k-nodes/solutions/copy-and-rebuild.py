def insert_sum_every_k(head, k):
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    out = []
    for start in range(0, len(values), k):
        group = values[start:start + k]  # the last group may be shorter
        total = sum(group)
        out.extend(group)
        out.append(total)
    first = None
    for value in reversed(out):
        first = ListNode(value, first)
    return first
