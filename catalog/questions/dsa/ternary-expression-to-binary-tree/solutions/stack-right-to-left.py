def ternary_tree(expression: str) -> list[str]:
    stack = []
    n = len(expression)
    for i in range(n - 1, -1, -1):
        c = expression[i]
        if c == '?' or c == ':':
            continue
        if i + 1 < n and expression[i + 1] == '?':
            true_branch = stack.pop()
            false_branch = stack.pop()
            stack.append((c, true_branch, false_branch))
        else:
            stack.append((c, None, None))
    out = []
    queue = [stack[-1]]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node is None:
            out.append('#')
            continue
        out.append(node[0])
        queue.append(node[1])
        queue.append(node[2])
    while out and out[-1] == '#':
        out.pop()
    return out
