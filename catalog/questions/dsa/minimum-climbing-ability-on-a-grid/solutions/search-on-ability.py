from collections import deque


def min_climbing_ability(grid: list[list[str]], start_row: int, start_col: int, end_row: int, end_col: int) -> int:
    rows = len(grid)
    cols = len(grid[0])
    end = (end_row, end_col)

    def reach(k: int) -> set[tuple[int, int]]:
        # The cells the climber can get to with ability k. It stops once it takes the end.
        reached = {(start_row, start_col)}
        waiting = deque(reached)
        while waiting:
            r, c = waiting.popleft()
            if (r, c) == end:
                break
            stepped = [
                (nr, nc)
                for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1))
                if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] == '.' and (nr, nc) not in reached
            ]
            # A jump of 1 is the step up, so jumps land from row r - 2 up to row top.
            top = max(r - k, 0)
            landed = [(nr, c) for nr in range(top, r - 1) if grid[nr][c] == '.' and (nr, c) not in reached]
            reached.update(stepped + landed)
            waiting.extend(stepped + landed)
        return reached

    # No jump in this grid can be longer than rows - 1. If that fails, every ability does.
    reached = reach(rows - 1)
    if end not in reached:
        return -1
    low, high = 0, rows - 1
    while low < high:
        mid = (low + high) // 2
        reached = reach(mid)
        works = end in reached
        if works:
            high = mid  # every larger ability works too
        else:
            low = mid + 1  # every smaller ability fails too
    return low
