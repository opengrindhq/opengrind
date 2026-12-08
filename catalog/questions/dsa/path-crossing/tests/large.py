"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_walk(rng):
    # A random walk of the full length: it almost always crosses itself early, so the scan can stop soon.
    return {"path": "".join("NESW"[rng.int(0, 3)] for _ in range(N))}


def staircase_long(rng):
    # Alternating north and east steps never revisit a square, so every step must be checked.
    return {"path": "NE" * (N // 2)}


def all_north(rng):
    # Every step goes north: no square repeats, and the walk is as long as allowed.
    return {"path": "N" * N}
