def is_k_balanced(head, k):
    # Wrong on purpose: asks for a gap below k, so a gap of exactly k fails.
    total = 0
    node = head
    while node:
        total += node.val
        node = node.next
    before = 0
    node = head
    while node:
        after = total - before - node.val
        gap = abs(before - after)
        if gap >= k:
            return False
        before += node.val
        node = node.next
    return True
