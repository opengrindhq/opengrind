def detect_cycle(head):
    seen = set()
    node = head
    while node is not None:
        if node.val in seen:
            return node
        seen.add(node.val)
        node = node.next
    return None
