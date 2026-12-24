def pair_sum(head: ListNode) -> int:
    n = 0
    node = head
    while node:
        n += 1
        node = node.next

    def value_at(k: int) -> int:
        node = head
        for _ in range(k):
            node = node.next
        return node.val

    best = 0
    for i in range(n // 2):
        j = n - 1 - i  # the twin of node i
        pair = value_at(i) + value_at(j)  # two walks, both from the head
        best = max(best, pair)
    return best
