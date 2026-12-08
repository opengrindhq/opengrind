def maximum_detonation(bombs: list[list[int]]) -> int:
    # Wrong on purpose: a bomb exactly on the edge of a blast's circle is not set off.
    n = len(bombs)

    def reaches(i: int, j: int) -> bool:
        xi, yi, ri = bombs[i]
        xj, yj, _ = bombs[j]
        dx, dy = xi - xj, yi - yj
        return dx * dx + dy * dy < ri * ri

    best = 0
    for start in range(n):
        seen = [False] * n
        seen[start] = True
        stack = [start]
        count = 0
        while stack:
            i = stack.pop()
            count += 1
            for j in range(n):
                if not seen[j] and reaches(i, j):
                    seen[j] = True
                    stack.append(j)
        best = max(best, count)
    return best
