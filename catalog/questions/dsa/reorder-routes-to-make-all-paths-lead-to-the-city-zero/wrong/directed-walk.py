def min_reorder(n: int, connections: list[list[int]]) -> int:
    outgoing = [[] for _ in range(n)]
    for a, b in connections:
        outgoing[a].append(b)
    seen = [False] * n
    seen[0] = True
    stack = [0]
    changes = 0
    while stack:
        city = stack.pop()
        # Mistake: only follows roads in the direction they point.
        for nxt in outgoing[city]:
            if not seen[nxt]:
                seen[nxt] = True
                changes += 1
                stack.append(nxt)
    return changes
