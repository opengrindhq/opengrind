def distance_between_nodes(root, a: int, b: int) -> int:
    parent = {id(root): None}
    pending = [root]
    node_a = node_b = None
    for node in pending:
        if node.val == a:
            node_a = node
        if node.val == b:
            node_b = node
        for child in (node.left, node.right):
            if child is not None:
                parent[id(child)] = node
                pending.append(child)
    # Climb from a to the root. Mark every node with its number of steps from a.
    steps_from_a = {}
    climb_a, steps_a = node_a, 0
    while climb_a is not None:
        steps_from_a[id(climb_a)] = steps_a
        steps_a += 1
        climb_a = parent[id(climb_a)]
    # Climb from b to the first marked node: the meeting point.
    climb_b, steps_b = node_b, 0
    while id(climb_b) not in steps_from_a:
        steps_b += 1
        climb_b = parent[id(climb_b)]
    return steps_from_a[id(climb_b)] + steps_b
