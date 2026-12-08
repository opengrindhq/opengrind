"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""
from collections import deque

ROWS = 200
COLS = 200


def _settle(grid):
    """Empties every brick that is not stable, so that the grid starts with stable bricks only."""
    held = [[False] * COLS for _ in range(ROWS)]
    queue = deque()
    for c in range(COLS):
        if grid[0][c]:
            held[0][c] = True
            queue.append((0, c))
    while queue:
        r, c = queue.popleft()
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < ROWS and 0 <= nc < COLS and grid[nr][nc] and not held[nr][nc]:
                held[nr][nc] = True
                queue.append((nr, nc))
    return [[1 if held[r][c] else 0 for c in range(COLS)] for r in range(ROWS)]


def random_field(rng):
    grid = [[1 if rng.int(1, 10) <= 8 else 0 for _ in range(COLS)] for _ in range(ROWS)]
    cells = [[r, c] for r in range(ROWS) for c in range(COLS)]
    rng.shuffle(cells)
    return {"grid": _settle(grid), "hits": cells}


def snake_field(rng):
    # Even rows are full; odd rows hold one brick that links the full rows into a single long chain.
    grid = [[0] * COLS for _ in range(ROWS)]
    for r in range(ROWS):
        if r % 2 == 0:
            grid[r] = [1] * COLS
        else:
            grid[r][COLS - 1 if (r // 2) % 2 == 0 else 0] = 1
    cells = [[r, c] for r in range(ROWS) for c in range(COLS) if grid[r][c] == 1]
    rng.shuffle(cells)
    return {"grid": grid, "hits": cells}


def full_field(rng):
    grid = [[1] * COLS for _ in range(ROWS)]
    cells = [[r, c] for r in range(ROWS) for c in range(COLS)]
    rng.shuffle(cells)
    return {"grid": grid, "hits": cells[: rng.int(20000, 40000)]}
