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
    # Every node on the way up from a, with its number of steps from a.
    steps_from_a = {}
    node, steps = node_a, 0
    while node is not None:
        steps_from_a[id(node)] = steps
        node = parent[id(node)]
        steps += 1
    # Climb from b until the walk meets a node already on a's way up.
    node, steps = node_b, 0
    while id(node) not in steps_from_a:
        node = parent[id(node)]
        steps += 1
    return steps + steps_from_a[id(node)]
