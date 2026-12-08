def get_intersection_node(head_a, head_b):
    seen = set()
    node = head_a
    while node is not None:
        seen.add(id(node))
        node = node.next
    node = head_b
    while node is not None:
        if id(node) in seen:
            return node
        node = node.next
    return None
