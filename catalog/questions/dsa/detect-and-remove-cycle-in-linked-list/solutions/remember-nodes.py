def remove_cycle(values: list[int], pos: int) -> list[int]:
    n = len(values)
    nodes = [ListNode(v, None) for v in values]
    for i in range(n - 1):
        nodes[i].next = nodes[i + 1]
    if pos >= 0:
        nodes[-1].next = nodes[pos]
    head = nodes[0]
    seen = set()
    tail = None  # the node passed just before this one
    node = head
    while node is not None:
        if node in seen:
            tail.next = None  # tail's link led back to a node already passed
            break
        seen.add(node)
        tail = node
        node = node.next
    result = []
    read = head
    for _ in range(n):
        result.append(read.val)
        read = read.next
    return result
