def is_stable(values: list[int], parent: list[int]) -> str:
    n = len(values)
    children = [[] for _ in range(n)]
    for i, p in enumerate(parent):
        if p != -1:
            children[p].append(i)

    for u in range(n):
        # Walk everything below u: the list grows as each node adds its children.
        below = list(children[u])
        total = 0
        for v in below:
            total += values[v]
            below.extend(children[v])
        count = len(below)
        scaled = values[u] * count  # compared with the total, so nothing is divided
        if count > 0 and scaled <= total:
            return "UNSTABLE"
    return "STABLE"
