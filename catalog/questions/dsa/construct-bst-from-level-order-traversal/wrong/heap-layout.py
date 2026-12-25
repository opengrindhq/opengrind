def construct_bst_inorder(level_order: list[int]) -> list[int]:
    # Wrong on purpose: places children by index, the way a heap does, as if no child were missing, and reads that tree in order.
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
