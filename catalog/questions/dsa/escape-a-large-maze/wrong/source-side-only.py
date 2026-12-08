from collections import deque


def is_escape_possible(blocked: list[list[int]], source: list[int], target: list[int]) -> bool:
    # Wrong on purpose: only the source's side is searched, so a walled-in target goes unnoticed.
    walls = {tuple(cell) for cell in blocked}
    start, goal = tuple(source), tuple(target)
    seen = {start}
    todo = deque([start])
    while todo:
        x, y = todo.popleft()
        if (x, y) == goal:
            return True
        for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
            if 0 <= nx < 10**6 and 0 <= ny < 10**6 and (nx, ny) not in walls and (nx, ny) not in seen:
                seen.add((nx, ny))
                todo.append((nx, ny))
        if len(seen) >= 20000:
            return True
    return False
