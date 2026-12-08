from collections import deque


def can_reach_end(cells: list[bool], m: int) -> bool:
    n = len(cells)
    seen = [False] * n
    seen[0] = True
    queue = deque([0])
    while queue:
        i = queue.popleft()
        if i == n - 1:
            return True
        for j in (i + 1, i - 1, i + m):
            if 0 <= j < n and cells[j] and not seen[j]:
                seen[j] = True
                queue.append(j)
    return False
