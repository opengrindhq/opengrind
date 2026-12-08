def build_order(n: int, deps: list[list[int]], target: int) -> list[int]:
    # Wrong on purpose: returns whatever was built, even when a cycle left packages unbuilt.
    need = [[] for _ in range(n)]
    dependents = [[] for _ in range(n)]
    for a, b in deps:
        need[a].append(b)
        dependents[b].append(a)
    members = [target]
    seen = {target}
    stack = [target]
    while stack:
        p = stack.pop()
        for q in need[p]:
            if q not in seen:
                seen.add(q)
                members.append(q)
                stack.append(q)
    waiting = {p: len(need[p]) for p in members}
    ready = [p for p in members if waiting[p] == 0]
    order = []
    while ready:
        p = ready.pop()
        order.append(p)
        for d in dependents[p]:
            if d in seen:
                waiting[d] -= 1
                if waiting[d] == 0:
                    ready.append(d)
    return order
