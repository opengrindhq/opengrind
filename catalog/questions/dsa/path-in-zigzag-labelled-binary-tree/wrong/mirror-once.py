def path_in_zig_zag_tree(label):
    # Turns the label into a position for its own row, but never turns the parent's position back into a label.
    path = [label]
    node = label
    while node > 1:
        row = node.bit_length()
        normal = node if row % 2 == 1 else (3 << (row - 1)) - 1 - node
        node = normal // 2
        path.append(node)
    return path[::-1]
