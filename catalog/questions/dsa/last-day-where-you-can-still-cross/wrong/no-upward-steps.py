from collections import deque

# Wrong on purpose: the walk never steps up, so a route that has to climb back is missed.


def latest_day_to_cross(row: int, col: int, cells: list[list[int]]) -> int:
    def can_cross(day: int) -> bool:
        # Walk from every dry top-row cell, moving down, left or right through dry cells.
        flooded = {(r - 1, c - 1) for r, c in cells[:day]}
        seen = set()
        queue = deque()
        for c in range(col):
            if (0, c) not in flooded:
                seen.add((0, c))
                queue.append((0, c))
        while queue:
            r, c = queue.popleft()
            if r == row - 1:
                return True
            for nr, nc in ((r + 1, c), (r, c + 1), (r, c - 1)):
                if 0 <= nr < row and 0 <= nc < col and (nr, nc) not in seen and (nr, nc) not in flooded:
                    seen.add((nr, nc))
                    queue.append((nr, nc))
        return False

    # Day 0 always crosses, and the whole grid flooded never does, so the answer lies between them.
    low, high = 0, row * col
    while high - low > 1:
        mid = (low + high) // 2
        if can_cross(mid):
            low = mid
        else:
            high = mid
    return low
