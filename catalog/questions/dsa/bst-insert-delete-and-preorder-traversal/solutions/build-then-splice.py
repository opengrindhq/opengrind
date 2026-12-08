def preorder_after_delete(values: list[int], target: int) -> list[int]:
    root = None
    for v in values:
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
    parent, cur = None, root
    while cur[0] != target:
        parent = cur
        cur = cur[1] if target < cur[0] else cur[2]
    if cur[1] is None or cur[2] is None:
        replacement = cur[1] if cur[1] is not None else cur[2]
    else:
        up, s = cur, cur[2]
        while s[1] is not None:
            up, s = s, s[1]
        if up is cur:
            s[1] = cur[1]
        else:
            up[1] = s[2]
            s[1], s[2] = cur[1], cur[2]
        replacement = s
    if parent is None:
        root = replacement
    elif parent[1] is cur:
        parent[1] = replacement
    else:
        parent[2] = replacement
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
