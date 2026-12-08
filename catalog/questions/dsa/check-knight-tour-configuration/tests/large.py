"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 7
MOVES = [(1, 2), (2, 1), (-1, 2), (-2, 1), (1, -2), (2, -1), (-1, -2), (-2, -1)]


def _free_moves(seen, r, c):
    return sum(1 for dr, dc in MOVES
               if 0 <= r + dr < N and 0 <= c + dc < N and not seen[r + dr][c + dc])


def _attempt(rng):
    # Warnsdorff's rule: move to the square with the fewest onward moves, breaking ties at random.
    seen = [[False] * N for _ in range(N)]
    grid = [[0] * N for _ in range(N)]
    r, c = 0, 0
    seen[0][0] = True
    for step in range(1, N * N):
        cands = [(r + dr, c + dc) for dr, dc in MOVES
                 if 0 <= r + dr < N and 0 <= c + dc < N and not seen[r + dr][c + dc]]
        if not cands:
            return None
        rng.shuffle(cands)
        r, c = min(cands, key=lambda x: _free_moves(seen, x[0], x[1]))
        seen[r][c] = True
        grid[r][c] = step
    return grid


def _valid_tour(rng):
    for _ in range(1000):
        grid = _attempt(rng)
        if grid is not None:
            return grid
    raise ValueError("no tour found")


def valid_seven(rng):
    return {"grid": _valid_tour(rng)}


def valid_seven_swapped(rng):
    # A real tour with its last two steps exchanged: every other move is still fine, so only the end breaks.
    grid = _valid_tour(rng)
    where = {}
    for r in range(N):
        for c in range(N):
            where[grid[r][c]] = (r, c)
    (r1, c1), (r2, c2) = where[47], where[48]
    grid[r1][c1], grid[r2][c2] = 48, 47
    return {"grid": grid}


def shuffled_seven(rng):
    values = list(range(N * N))
    rng.shuffle(values)
    return {"grid": [values[r * N:(r + 1) * N] for r in range(N)]}
