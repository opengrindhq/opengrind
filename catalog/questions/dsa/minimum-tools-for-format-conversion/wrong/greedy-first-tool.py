def min_tools(tools, source, target):
    # Wrong on purpose: take the first unused tool that lists the current format, and jump to its last format.
    used = set()
    path = []
    cur = source
    while cur != target:
        options = [i for i, tool in enumerate(tools) if i not in used and cur in tool]
        if not options:
            return path
        i = options[0]
        used.add(i)
        path.append(i)
        cur = tools[i][-1]
    return path
