from collections import deque


def latest_day_to_cross(row: int, col: int, cells: list[list[int]]) -> int:
    def can_cross(day: int) -> bool:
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
            for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                if 0 <= nr < row and 0 <= nc < col and (nr, nc) not in seen and (nr, nc) not in flooded:
                    seen.add((nr, nc))
                    queue.append((nr, nc))
        return False

    day = 0
    while day < len(cells) and can_cross(day + 1):
        day += 1
    return day
