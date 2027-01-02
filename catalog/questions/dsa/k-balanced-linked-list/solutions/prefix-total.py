def is_k_balanced(head, k):
    total = 0
    node = head
    while node:
        total += node.val
        node = node.next
    before = 0
    node = head
    while node:
        # before, this node's value and after always add up to total.
        after = total - before - node.val
        gap = abs(before - after)
        if gap > k:
            return False
        before += node.val
        node = node.next
    return True
