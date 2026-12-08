"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    # A small hall with a random mix of good and broken seats.
    rows, cols = rng.int(2, 5), rng.int(2, 5)
    return {"seats": [["#" if rng.int(0, 3) == 0 else "." for _ in range(cols)] for _ in range(rows)]}


def full_hall(rng):
    # Every seat good at the largest size: the answer is as big as this hall gets.
    return {"seats": [["." for _ in range(8)] for _ in range(8)]}


def random_dense(rng):
    # The largest hall, with about a quarter of the seats broken.
    return {"seats": [["#" if rng.int(0, 3) == 0 else "." for _ in range(8)] for _ in range(8)]}


def random_sparse(rng):
    # The largest hall, with about three quarters of the seats broken.
    return {"seats": [["." if rng.int(0, 3) == 0 else "#" for _ in range(8)] for _ in range(8)]}
