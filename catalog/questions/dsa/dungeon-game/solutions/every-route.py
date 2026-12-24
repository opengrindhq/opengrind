def calculate_minimum_h_p(dungeon: list[list[int]]) -> int:
    rows, cols = len(dungeon), len(dungeon[0])
    best = float("inf")

    def walk(i: int, j: int, running: int, lowest: float) -> None:
        # running: sum of the rooms before this one; lowest: the smallest that sum has been
        nonlocal best
        total = running + dungeon[i][j]
        low = min(lowest, total)
        start = max(1, 1 - low)  # enough to have 1 left at the lowest point so far
        if i == rows - 1 and j == cols - 1:
            best = min(best, start)
            return
        if i + 1 < rows:
            move = "down"
            walk(i + 1, j, total, low)
        if j + 1 < cols:
            move = "right"
            walk(i, j + 1, total, low)

    walk(0, 0, 0, float("inf"))
    return int(best)
