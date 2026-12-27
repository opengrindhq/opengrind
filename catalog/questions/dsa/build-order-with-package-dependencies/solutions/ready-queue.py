def build_order(n: int, deps: list[list[int]], target: int) -> list[int]:
    need = [[] for _ in range(n)]
    dependents = [[] for _ in range(n)]
    for a, b in deps:
        need[a].append(b)
        dependents[b].append(a)
    # Collect every package the target needs, directly or through others.
    members = [target]
    seen = {target}
    stack = [target]
    while stack:
        p = stack.pop()
        found = []  # packages met for the first time here
        for q in need[p]:
            if q not in seen:
                seen.add(q)
                members.append(q)
                found.append(q)
        stack.extend(found)
    # How many unbuilt packages each member still waits for.
    waiting = {m: len(need[m]) for m in members}
    ready = [m for m in members if waiting[m] == 0]
    order = []
    while ready:
        built = ready.pop()
        order.append(built)
        freed = []  # packages left with nothing to wait for
        for d in dependents[built]:
            if d in seen:
                left = waiting[d] - 1
                waiting[d] = left
                if left == 0:
                    freed.append(d)
        ready.extend(freed)
    # Each member left unbuilt waits for another left unbuilt, so there is a cycle.
    if len(order) < len(members):
        return []
    return order
