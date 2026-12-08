"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def _grid(rng, chance_per_thousand):
    return [["B" if rng.int(1, 1000) <= chance_per_thousand else "W" for _ in range(N)] for _ in range(N)]


def sparse_random(rng):
    # About 3 black pixels in every 1,000 cells: most black pixels are alone.
    return {"picture": _grid(rng, 3)}


def dense_random(rng):
    # About half the cells are black: almost every row and column has many black pixels.
    return {"picture": _grid(rng, 500)}


def permutation_grid(rng):
    # One black pixel in each row and each column, at a shuffled column per row.
    columns = list(range(N))
    rng.shuffle(columns)
    picture = [["W"] * N for _ in range(N)]
    for i in range(N):
        picture[i][columns[i]] = "B"
    return {"picture": picture}
