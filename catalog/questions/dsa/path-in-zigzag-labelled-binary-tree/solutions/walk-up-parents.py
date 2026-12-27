def path_in_zig_zag_tree(label):
    path = [label]
    node = label
    while node > 1:
        row = node.bit_length()
        # Row r runs from 2^(r-1) to 2^r - 1, so its two ends add up to 3 * 2^(r-1) - 1.
        ends = (3 << (row - 1)) - 1
        ends_above = (3 << (row - 2)) - 1
        # The number this spot would have if every row ran left to right.
        plain = node if row % 2 == 1 else ends - node
        above = plain // 2
        # The row above may run right to left, so turn the plain number back into a label.
        parent = above if (row - 1) % 2 == 1 else ends_above - above
        node = parent
        path.append(node)
    return path[::-1]
