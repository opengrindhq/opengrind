def count_turns(root: TreeNode, source: int, destination: int) -> int:
    parent = {}
    side = {}
    stack = [root]
    while stack:
        node = stack.pop()
        if node.left is not None:
            parent[node.left.val] = node.val
            side[node.left.val] = 'L'
            stack.append(node.left)
        if node.right is not None:
            parent[node.right.val] = node.val
            side[node.right.val] = 'R'
            stack.append(node.right)

    # Every node from source up to the root, source included.
    value = source
    above_source = {value}
    while value in parent:
        value = parent[value]
        above_source.add(value)

    # Climb from destination to the first node that is also above source.
    meet = destination
    dest_labels = []
    while meet not in above_source:
        label = side[meet]
        meet = parent[meet]
        dest_labels.append(label)

    value = source
    source_labels = []
    while value != meet:
        label = side[value]
        value = parent[value]
        source_labels.append(label)

    # The path climbs with source_labels, then goes down with dest_labels reversed.
    path = source_labels + dest_labels[::-1]
    turns = 0
    for i in range(1, len(path)):
        before = path[i - 1]
        after = path[i]
        if before != after:
            turns += 1
    return turns
