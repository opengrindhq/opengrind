def path_in_zig_zag_tree(label):
    path = [label]
    node = label
    while node > 1:
        row = node.bit_length()
        # Position of the node as if its row ran left to right.
        normal = node if row % 2 == 1 else (3 << (row - 1)) - 1 - node
        parent = normal // 2
        # The parent's row may run right to left, so turn its position back into a label.
        if (row - 1) % 2 == 0:
            parent = (3 << (row - 2)) - 1 - parent
        node = parent
        path.append(node)
    return path[::-1]
