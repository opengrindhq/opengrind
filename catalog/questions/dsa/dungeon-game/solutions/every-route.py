def calculate_minimum_h_p(dungeon: list[list[int]]) -> int:
    rows, cols = len(dungeon), len(dungeon[0])
    best = float("inf")

    def walk(i: int, j: int, running: int, lowest: float) -> None:
        nonlocal best
        running += dungeon[i][j]
        lowest = min(lowest, running)
        if i == rows - 1 and j == cols - 1:
            best = min(best, max(1, 1 - lowest))
            return
        if i + 1 < rows:
            walk(i + 1, j, running, lowest)
        if j + 1 < cols:
            walk(i, j + 1, running, lowest)

    walk(0, 0, 0, float("inf"))
    return int(best)
