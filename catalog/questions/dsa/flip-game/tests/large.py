"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def all_plus(rng):
    return {"current_state": "+" * N}


def random_row(rng):
    return {"current_state": "".join("+" if rng.int(0, 1) else "-" for _ in range(N))}


def alternating(rng):
    return {"current_state": "+-" * (N // 2)}
