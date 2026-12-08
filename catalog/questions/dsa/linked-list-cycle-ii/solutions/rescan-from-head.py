def detect_cycle(head):
    node, steps = head, 0
    while node is not None:
        probe = head
        for _ in range(steps):
            if probe is node:
                return node
            probe = probe.next
        node = node.next
        steps += 1
    return None
