from collections import deque


def can_reach_end(cells: list[bool], m: int) -> bool:
    n = len(cells)
    seen = [False] * n
    seen[0] = True
    waiting = deque([0])
    while waiting:
        i = waiting.popleft()
        if i == n - 1:
            return True
        right = i + 1
        left = i - 1
        jump = i + m
        for j in (right, left, jump):
            if 0 <= j < n and cells[j] and not seen[j]:
                seen[j] = True
                waiting.append(j)
    return False
