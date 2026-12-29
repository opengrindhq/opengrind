import sys

def min_operations(grid: list[list[int]]) -> int:
    sys.setrecursionlimit(20000)
    rows, cols = len(grid), len(grid[0])
    # match[light] is the dark cell that shares a domino with this light cell, or -1.
    match = [-1] * (rows * cols)

    # Can this dark cell get a domino, moving the dominoes of other dark cells if needed?
    def try_cell(dark: int, seen: set[int]) -> bool:
        r, c = divmod(dark, cols)
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if not (0 <= nr < rows and 0 <= nc < cols) or grid[nr][nc] != 1:
                continue
            light = nr * cols + nc
            if light in seen:
                continue
            seen.add(light)
            holder = match[light]
            if holder == -1 or try_cell(holder, seen):
                match[light] = dark
                return True
        return False

    def take_turn(newcomer: int) -> bool:
        placed = try_cell(newcomer, set())
        return placed

    dominoes = 0
    for row in range(rows):
        for col in range(cols):
            if grid[row][col] == 1 and (row + col) % 2 == 0 and take_turn(row * cols + col):
                dominoes += 1
    return dominoes
