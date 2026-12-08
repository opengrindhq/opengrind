def postfix_to_prefix(expr: str) -> str:
    n = len(expr)
    left = [-1] * n
    right = [-1] * n
    pending = []
    for i, ch in enumerate(expr):
        if ch.isalpha():
            pending.append(i)
        else:
            right[i] = pending.pop()
            left[i] = pending.pop()
            pending.append(i)
    out = []
    todo = [pending[-1]]
    while todo:
        v = todo.pop()
        out.append(expr[v])
        if right[v] != -1:
            todo.append(right[v])
        if left[v] != -1:
            todo.append(left[v])
    return ''.join(out)
