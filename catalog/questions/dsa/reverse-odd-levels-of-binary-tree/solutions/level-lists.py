def reverse_odd_levels(root):
    nodes = [root] if root is not None else []
    level = 0
    while nodes:
        odd = level % 2 == 1
        values = [node.val for node in nodes]
        new_values = values[::-1] if odd else values
        for node, value in zip(nodes, new_values):
            node.val = value
        # Values move, nodes don't, so the children still come out left to right.
        next_nodes = []
        for node in nodes:
            if node.left is not None:
                next_nodes.append(node.left)
                next_nodes.append(node.right)
        nodes = next_nodes
        level += 1
    return root
