from collections import deque


def is_escape_possible(blocked: list[list[int]], source: list[int], target: list[int]) -> bool:
    # Wrong on purpose: the grid edges are never checked, so the search can walk off the grid and come back around.
    walls = {tuple(cell) for cell in blocked}

    def reach(start, goal):
        seen = {start}
        todo = deque([start])
        while todo:
            x, y = todo.popleft()
            if (x, y) == goal:
                return True
            for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if (nx, ny) not in walls and (nx, ny) not in seen:
                    seen.add((nx, ny))
                    todo.append((nx, ny))
            if len(seen) >= 20000:
                return None
        return False

    first = reach(tuple(source), tuple(target))
    if first is not None:
        return first
    return reach(tuple(target), tuple(source)) is not False
