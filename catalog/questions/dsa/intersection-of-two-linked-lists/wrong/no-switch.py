def get_intersection_node(head_a, head_b):
    # Wrong on purpose: walks both lists in step and never switches either pointer to the other head.
    a, b = head_a, head_b
    while a is not b:
        a = a.next if a is not None else None
        b = b.next if b is not None else None
    return a
