def get_intersection_node(head_a, head_b):
    # Wrong on purpose: stops at the first pair of current nodes with equal values, not the same node.
    if head_a is None or head_b is None:
        return None
    a, b = head_a, head_b
    while True:
        if a is None and b is None:
            return None
        if a is not None and b is not None and a.val == b.val:
            return a
        a = a.next if a is not None else head_b
        b = b.next if b is not None else head_a
