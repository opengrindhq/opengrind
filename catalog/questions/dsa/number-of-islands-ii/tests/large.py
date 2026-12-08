"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
K = 10000


def random_cells(rng):
    # Random cells, repeats allowed: the count changes in many small steps.
    cells = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(K)]
    return {"n": N, "m": N, "positions": cells}


def snake(rng):
    # Ten full rows filled in a snake: every new cell touches the one before, so one long island grows.
    cells = []
    for r in range(10):
        cols = range(N) if r % 2 == 0 else range(N - 1, -1, -1)
        for c in cols:
            cells.append([r, c])
    return {"n": N, "m": N, "positions": cells}


def checkers(rng):
    # Cells on one colour of a checkerboard, so no two ever touch: the count only climbs.
    seen = set()
    cells = []
    while len(cells) < K:
        r = rng.int(0, N - 1)
        c = rng.int(0, N - 1)
        if (r + c) % 2 == 0 and (r, c) not in seen:
            seen.add((r, c))
            cells.append([r, c])
    return {"n": N, "m": N, "positions": cells}
