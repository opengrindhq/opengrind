def nest_flat(ids: list[int], parent_ids: list[int]) -> str:
    children = {}
    for node, parent in zip(ids, parent_ids):
        children.setdefault(parent, []).append(node)
    parts = []
    stack = [children[0][0]]
    while stack:
        item = stack.pop()
        if isinstance(item, str):
            parts.append(item)
            continue
        parts.append(str(item))
        kids = children.get(item)
        if kids:
            parts.append('[')
            stack.append(']')
            for j in range(len(kids) - 1, -1, -1):
                if j < len(kids) - 1:
                    stack.append(',')
                stack.append(kids[j])
    return ''.join(parts)
