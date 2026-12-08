"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def _grid(rng, m, n, lo, hi):
    return [[rng.int(lo, hi) for _ in range(n)] for _ in range(m)]


def random_grid(rng):
    # The bottom-right cell is 0, so the best score is 0 and every higher score has to be ruled out first.
    grid = _grid(rng, N, N, 0, 10**9)
    grid[N - 1][N - 1] = 0
    return {"grid": grid}


def all_max(rng):
    return {"grid": [[10**9] * N for _ in range(N)]}


def small_random(rng):
    return {"grid": _grid(rng, 6, 7, 0, 9)}
