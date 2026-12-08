def construct_bst_inorder(level_order: list[int]) -> list[int]:
    # Wrong on purpose: lays the values out as a complete tree, the way a heap stores them, and reads that tree in order.
    n = len(level_order)
    out = []

    def walk(i):
        if i >= n:
            return
        walk(2 * i + 1)
        out.append(level_order[i])
        walk(2 * i + 2)

    walk(0)
    return out
