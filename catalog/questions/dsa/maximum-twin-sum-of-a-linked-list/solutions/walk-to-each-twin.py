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

    return max(value_at(i) + value_at(n - 1 - i) for i in range(n // 2))
