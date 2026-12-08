def has_cycle(head):
    # Wrong on purpose: treats a repeated value as a loop.
    seen = set()
    node = head
    while node is not None:
        if node.val in seen:
            return True
        seen.add(node.val)
        node = node.next
    return False
