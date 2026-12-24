def calculate_minimum_h_p(dungeon: list[list[int]]) -> int:
    rows, cols = len(dungeon), len(dungeon[0])
    i = j = 0
    running = 0
    lowest = float("inf")
    while True:
        running += dungeon[i][j]
        lowest = min(lowest, running)
        start = max(1, 1 - lowest)
        if i == rows - 1 and j == cols - 1:
            break
        options = []
        if i + 1 < rows:
            options.append((dungeon[i + 1][j], i + 1, j))
        if j + 1 < cols:
            options.append((dungeon[i][j + 1], i, j + 1))
        _, i, j = max(options)
    return int(start)
