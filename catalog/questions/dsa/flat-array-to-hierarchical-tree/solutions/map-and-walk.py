def nest_flat(ids: list[int], parent_ids: list[int]) -> str:
    children = {}
    for node, parent in zip(ids, parent_ids):
        siblings = children.setdefault(parent, [])
        siblings.append(node)
    root = children[0][0]
    written = []
    stack = [root]  # what is still to write, next piece last
    while stack:
        item = stack.pop()
        if isinstance(item, str):  # a comma or a closing bracket
            written.append(item)
            continue
        written.append(str(item))
        kids = children.get(item)
        if kids:
            written.append('[')
            stack.append(']')
            # Last child first, so the first child ends on top.
            for j in range(len(kids) - 1, -1, -1):
                if j < len(kids) - 1:
                    stack.append(',')
                stack.append(kids[j])
    return ''.join(written)
