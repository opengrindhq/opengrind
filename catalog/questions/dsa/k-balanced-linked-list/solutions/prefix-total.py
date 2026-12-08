def is_k_balanced(head, k):
    total = 0
    node = head
    while node:
        total += node.val
        node = node.next
    prefix = 0
    node = head
    while node:
        if abs(2 * prefix + node.val - total) > k:
            return False
        prefix += node.val
        node = node.next
    return True
