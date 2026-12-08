"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_walk(rng):
    # Moves in all four directions at random, with a small budget of changes, so the cap on moves matters.
    return {"s": "".join("NSEW"[rng.int(0, 3)] for _ in range(N)), "k": rng.int(0, 50)}


def all_north(rng):
    # The walk never turns, so no change can help it beyond the moves it already makes.
    return {"s": "N" * N, "k": 0}


def full_budget(rng):
    # Every move may be changed, so the answer is limited only by how many moves the walk has.
    return {"s": "".join("NSEW"[rng.int(0, 3)] for _ in range(N)), "k": N}
