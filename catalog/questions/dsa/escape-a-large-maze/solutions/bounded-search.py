from collections import deque

SIZE = 10**6
LIMIT = 20000  # a closed area made by 200 blocked cells holds fewer cells than this


def is_escape_possible(blocked: list[list[int]], source: list[int], target: list[int]) -> bool:
    walls = set()
    for cell in blocked:
        walls.add(tuple(cell))

    def reach(start, goal):
        # True: the goal was reached. False: the search ran out of cells, so the area is closed.
        # None: the search hit LIMIT, so the area is open.
        seen = {start}
        todo = deque([start])
        while todo:
            x, y = todo.popleft()
            if (x, y) == goal:
                return True
            for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if 0 <= nx < SIZE and 0 <= ny < SIZE and (nx, ny) not in walls and (nx, ny) not in seen:
                    seen.add((nx, ny))
                    todo.append((nx, ny))
            if len(seen) >= LIMIT:
                return None
        return False

    first = reach(tuple(source), tuple(target))
    if first is not None:
        return first
    return reach(tuple(target), tuple(source)) is not False
