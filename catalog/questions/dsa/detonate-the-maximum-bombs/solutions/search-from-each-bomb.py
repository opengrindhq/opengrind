from collections import deque


def maximum_detonation(bombs: list[list[int]]) -> int:
    n = len(bombs)

    def reaches(i: int, j: int) -> bool:
        xi, yi, ri = bombs[i]
        xj, yj, _ = bombs[j]
        dx, dy = xi - xj, yi - yj
        return dx * dx + dy * dy <= ri * ri

    best = 0
    for start in range(n):
        seen = [False] * n
        seen[start] = True
        queue = deque([start])
        count = 0
        while queue:
            i = queue.popleft()
            count += 1
            for j in range(n):
                if not seen[j] and reaches(i, j):
                    seen[j] = True
                    queue.append(j)
        best = max(best, count)
    return best
