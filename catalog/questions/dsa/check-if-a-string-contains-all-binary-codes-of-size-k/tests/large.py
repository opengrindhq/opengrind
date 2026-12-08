"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500_000


def random_bits(rng):
    return {"s": "".join("01"[rng.int(0, 1)] for _ in range(N)), "k": 10}


def random_bits_k20(rng):
    return {"s": "".join("01"[rng.int(0, 1)] for _ in range(N)), "k": 20}


def zeros_k20(rng):
    # One long run of zeros: only the all-zero code can appear.
    return {"s": "0" * N, "k": 20}
