from collections import deque


def latest_day_to_cross(row: int, col: int, cells: list[list[int]]) -> int:
    bottom = row - 1

    def reach(flooded: set[tuple[int, int]]) -> set[tuple[int, int]]:
        # The dry cells a walk can get to from the top row. It stops once it stands on the bottom row.
        reached = {(0, c) for c in range(col) if (0, c) not in flooded}
        queue = deque(sorted(reached))
        while queue:
            r, c = queue.popleft()
            if r == bottom:
                break
            fresh = [
                (nr, nc)
                for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1))
                if 0 <= nr < row and 0 <= nc < col and (nr, nc) not in flooded and (nr, nc) not in reached
            ]
            reached.update(fresh)
            queue.extend(fresh)
        return reached

    day = 0
    while day < len(cells):
        next_day = day + 1
        flooded = {(r - 1, c - 1) for r, c in cells[:next_day]}
        reached = reach(flooded)
        crosses = any(r == bottom for r, c in reached)
        if not crosses:
            break  # a flooded cell never dries, so no later day crosses either
        day = next_day
    return day
