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

    for k in range(rows):
        reached = reach(k)
        if end in reached:
            return k
    return -1
