from collections import deque


def latest_day_to_cross(row: int, col: int, cells: list[list[int]]) -> int:
    # Wrong on purpose: the walk may only start at the top-left corner.
    def can_cross(day: int) -> bool:
        flooded = {(r - 1, c - 1) for r, c in cells[:day]}
        if (0, 0) in flooded:
            return False
        seen = {(0, 0)}
        queue = deque([(0, 0)])
        while queue:
            r, c = queue.popleft()
            if r == row - 1:
                return True
            for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                if 0 <= nr < row and 0 <= nc < col and (nr, nc) not in seen and (nr, nc) not in flooded:
                    seen.add((nr, nc))
                    queue.append((nr, nc))
        return False

    low, high = 0, row * col
    while high - low > 1:
        mid = (low + high) // 2
        if can_cross(mid):
            low = mid
        else:
            high = mid
    return low
