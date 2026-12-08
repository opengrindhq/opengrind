def garden_no_adj(n, paths):
    # Wrong on purpose: records each path in one direction only.
    neighbours = [[] for _ in range(n + 1)]
    for x, y in paths:
        neighbours[x].append(y)
    answer = [0] * (n + 1)
    for garden in range(1, n + 1):
        taken = {answer[h] for h in neighbours[garden] if answer[h]}
        answer[garden] = next(t for t in range(1, 5) if t not in taken)
    return answer[1:]
