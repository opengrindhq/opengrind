def is_k_balanced(head, k):
    # Wrong on purpose: treats the bound as strict, so a gap exactly equal to K fails.
    total = 0
    node = head
    while node:
        total += node.val
        node = node.next
    prefix = 0
    node = head
    while node:
        if abs(2 * prefix + node.val - total) >= k:
            return False
        prefix += node.val
        node = node.next
    return True
