def check(args, expected, actual):
    n = args['n']
    deps = args['deps']
    target = args['target']
    need = [[] for _ in range(n)]
    for a, b in deps:
        need[a].append(b)
    closure = {target}
    stack = [target]
    while stack:
        p = stack.pop()
        for q in need[p]:
            if q not in closure:
                closure.add(q)
                stack.append(q)
    waiting = {p: len(need[p]) for p in closure}
    dependents = {p: [] for p in closure}
    for p in closure:
        for q in need[p]:
            dependents[q].append(p)
    ready = [p for p in closure if waiting[p] == 0]
    built = 0
    while ready:
        p = ready.pop()
        built += 1
        for d in dependents[p]:
            waiting[d] -= 1
            if waiting[d] == 0:
                ready.append(d)
    if built < len(closure):
        return actual == []
    if not isinstance(actual, list) or sorted(actual) != sorted(closure):
        return False
    pos = {p: i for i, p in enumerate(actual)}
    for p in closure:
        for q in need[p]:
            if pos[q] > pos[p]:
                return False
    return True
