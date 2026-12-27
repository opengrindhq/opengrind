def detonation_time(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    state = [row[:] for row in grid]
    minute = 0
    while True:
        # Collect first, so a bomb set off in this minute waits for the next one.
        exploding = [(r, c) for r in range(rows) for c in range(cols) if state[r][c] == 2]
        if not exploding:
            break
        minute += 1
        for r, c in exploding:
            state[r][c] = 3
            for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
                if 0 <= nr < rows and 0 <= nc < cols and state[nr][nc] == 1:
                    state[nr][nc] = 2
    if any(1 in row for row in state):
        return -1
    return minute
