from collections import deque


def maximum_detonation(bombs: list[list[int]]) -> int:
    n = len(bombs)
    best = 0
    for start in range(n):
        seen = [False] * n  # the bombs this start has set off
        seen[start] = True
        queue = deque([start])  # gone off, but their circles not yet checked
        count = 0
        while queue:
            i = queue.popleft()
            count += 1
            for j in range(n):
                if seen[j]:
                    continue
                dx = bombs[i][0] - bombs[j][0]
                dy = bombs[i][1] - bombs[j][1]
                r = bombs[i][2]
                if dx * dx + dy * dy <= r * r:  # only the radius of bomb i counts
                    seen[j] = True
                    queue.append(j)
        best = max(best, count)
    return best
