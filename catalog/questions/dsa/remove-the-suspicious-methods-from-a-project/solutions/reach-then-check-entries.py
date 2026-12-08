def remaining_methods(n: int, k: int, invocations: list[list[int]]) -> list[int]:
    callees = [[] for _ in range(n)]
    for a, b in invocations:
        callees[a].append(b)
    suspicious = [False] * n
    suspicious[k] = True
    pending = [k]
    while pending:
        method = pending.pop()
        for callee in callees[method]:
            if not suspicious[callee]:
                suspicious[callee] = True
                pending.append(callee)
    for a, b in invocations:
        if suspicious[b] and not suspicious[a]:
            return list(range(n))
    return [m for m in range(n) if not suspicious[m]]
