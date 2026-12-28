def count_turns(root: TreeNode, source: int, destination: int) -> int:
    # Wrong on purpose: counts turns on each side of the top node separately and never at the top node.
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
    above_source = {source}
    node = source
    while node in parent:
        node = parent[node]
        above_source.add(node)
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

    turns = 0
    for labels in (source_labels, dest_labels):
        side_turns = 0
        for i in range(1, len(labels)):
            if labels[i] != labels[i - 1]:
                side_turns += 1
        turns += side_turns
    return turns
