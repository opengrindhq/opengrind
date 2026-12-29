def finish_order(n: int, pairs: list[list[int]]) -> list[int]:
    behind = [[] for _ in range(n)]
    ahead = [0] * n
    for a, b in pairs:
        behind[a].append(b)
        ahead[b] += 1
    free = [i for i in range(n) if ahead[i] == 0]
    forced = True
    order = []
    while free:
        if len(free) > 1:
            forced = False
        racer = free.pop()
        order.append(racer)
        for later in behind[racer]:
            ahead[later] -= 1
            if ahead[later] == 0:
                free.append(later)
    if len(order) < n:
        return [0, -1, -1]
    if not forced:
        return [2, -1, -1]
    return [1, order[0], order[-1]]
