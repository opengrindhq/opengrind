def maximum_detonation(bombs: list[list[int]]) -> int:
    # Wrong on purpose: a blast is treated as going both ways, so groups of bombs are joined together.
    n = len(bombs)

    def reaches(i: int, j: int) -> bool:
        xi, yi, ri = bombs[i]
        xj, yj, _ = bombs[j]
        dx, dy = xi - xj, yi - yj
        return dx * dx + dy * dy <= ri * ri

    adjacent = [[] for _ in range(n)]
    for i in range(n):
        for j in range(n):
            if i != j and (reaches(i, j) or reaches(j, i)):
                adjacent[i].append(j)

    best = 0
    seen = [False] * n
    for start in range(n):
        if seen[start]:
            continue
        seen[start] = True
        stack = [start]
        size = 0
        while stack:
            i = stack.pop()
            size += 1
            for j in adjacent[i]:
                if not seen[j]:
                    seen[j] = True
                    stack.append(j)
        best = max(best, size)
    return best
