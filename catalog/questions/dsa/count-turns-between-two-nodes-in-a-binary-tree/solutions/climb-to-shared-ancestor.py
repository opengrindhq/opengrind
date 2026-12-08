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
    # Every node from source up to the root.
    above_source = {source}
    node = source
    while node in parent:
        node = parent[node]
        above_source.add(node)
    # Climb from destination to the first node that is also above source.
    dest_labels = []
    node = destination
    while node not in above_source:
        dest_labels.append(side[node])
        node = parent[node]
    meet = node
    source_labels = []
    node = source
    while node != meet:
        source_labels.append(side[node])
        node = parent[node]
    # The path climbs with source_labels, then descends with dest_labels reversed.
    path = source_labels + dest_labels[::-1]
    return sum(1 for i in range(1, len(path)) if path[i] != path[i - 1])
