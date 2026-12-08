import sys

def min_operations(grid: list[list[int]]) -> int:
    sys.setrecursionlimit(20000)
    rows, cols = len(grid), len(grid[0])
    match = {}

    # Cells with (r + c) even are the left side; each augmenting search marks the cells it visits.
    def try_cell(cell, seen):
        r, c = cell
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if not (0 <= nr < rows and 0 <= nc < cols) or grid[nr][nc] != 1 or (nr, nc) in seen:
                continue
            seen.add((nr, nc))
            if (nr, nc) not in match or try_cell(match[(nr, nc)], seen):
                match[(nr, nc)] = cell
                return True
        return False

    pairs = 0
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 1 and (r + c) % 2 == 0 and try_cell((r, c), set()):
                pairs += 1
    return pairs
