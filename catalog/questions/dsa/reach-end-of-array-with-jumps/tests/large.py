"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def open_max_jump(rng):
    # Every cell safe, and m at its limit: the walk is single steps and the jump never fits.
    return {"cells": [True] * N, "m": 100_000}


def random_safe(rng):
    cells = [rng.int(1, 10) <= 8 for _ in range(N)]
    cells[0] = True
    return {"cells": cells, "m": rng.int(2, 500)}


def open_line(rng):
    return {"cells": [True] * N, "m": 1}


def blocked_line(rng):
    # With m of 1 there is no way over the obstacle at the second-to-last cell.
    cells = [True] * N
    cells[N - 2] = False
    return {"cells": cells, "m": 1}
