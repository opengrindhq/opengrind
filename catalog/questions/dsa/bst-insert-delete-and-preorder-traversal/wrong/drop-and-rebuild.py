def preorder_after_delete(values: list[int], target: int) -> list[int]:
    # Wrong on purpose: drop the target and rebuild the tree from what is left.
    rest = [v for v in values if v != target]
    root = None
    for v in rest:
        node = [v, None, None]
        if root is None:
            root = node
            continue
        cur = root
        while True:
            side = 1 if v < cur[0] else 2
            if cur[side] is None:
                cur[side] = node
                break
            cur = cur[side]
    out = []
    stack = [root] if root is not None else []
    while stack:
        n = stack.pop()
        out.append(n[0])
        if n[2] is not None:
            stack.append(n[2])
        if n[1] is not None:
            stack.append(n[1])
    return out
