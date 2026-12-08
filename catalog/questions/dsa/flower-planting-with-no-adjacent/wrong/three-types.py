def garden_no_adj(n, paths):
    # Wrong on purpose: only uses types 1 to 3, falling back to 3 when all three are taken.
    neighbours = [[] for _ in range(n + 1)]
    for x, y in paths:
        neighbours[x].append(y)
        neighbours[y].append(x)
    answer = [0] * (n + 1)
    for garden in range(1, n + 1):
        taken = {answer[h] for h in neighbours[garden] if answer[h]}
        answer[garden] = next((t for t in (1, 2, 3) if t not in taken), 3)
    return answer[1:]
