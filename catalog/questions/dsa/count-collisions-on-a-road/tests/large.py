"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_road(rng):
    return {"directions": "".join("LRS"[rng.int(0, 2)] for _ in range(N))}


def head_on(rng):
    # Every right-mover meets a left-mover in the middle: a long chain of crashes.
    return {"directions": "R" * 50_000 + "L" * 50_000}


def edges_with_stops(rng):
    # Cars at both ends leave the road; the stopped stretch in the middle never moves.
    return {"directions": "L" * 30_000 + "S" * 40_000 + "R" * 30_000}
