def pair_sum(head: ListNode) -> int:
    values = []
    node = head
    while node:
        values.append(node.val)
        node = node.next
    n = len(values)
    best = 0
    for i in range(n // 2):
        j = n - 1 - i  # the twin of index i
        pair = values[i] + values[j]
        best = max(best, pair)
    return best
