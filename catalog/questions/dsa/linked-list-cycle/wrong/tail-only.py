def has_cycle(head):
    # Wrong on purpose: only a loop that returns to the head counts.
    node = head
    steps = 0
    while node is not None and steps <= 100_000:
        if head is not None and node.next is head:
            return True
        node = node.next
        steps += 1
    return False
