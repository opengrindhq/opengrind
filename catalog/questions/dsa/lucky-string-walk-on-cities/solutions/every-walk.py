def min_mismatches(codes: list[str], roads: list[list[int]], target: str) -> int:
    n = len(codes)
    k = len(target) // 3
    adj = [[] for _ in range(n)]
    for a, b in roads:
        adj[a].append(b)
        adj[b].append(a)
    best = len(target)  # no walk can get more letters wrong than this

    def cost(city, start):
        return sum(codes[city][i] != target[start + i] for i in range(3))

    walk = [0] * k   # the city at each block
    count = [0] * k  # the mismatches so far, after each block

    def extend(t):
        nonlocal best
        if t == k:
            total = count[k - 1]
            best = min(best, total)
            return
        options = adj[walk[t - 1]] if t > 0 else range(n)
        before = count[t - 1] if t > 0 else 0
        for city in options:
            walk[t] = city
            count[t] = before + cost(city, 3 * t)
            extend(t + 1)

    extend(0)
    return best
