"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    s = "".join("1" if rng.int(0, 1) else "0" for _ in range(N))
    target = "".join("1" if rng.int(0, 1) else "0" for _ in range(N))
    return {"s": s, "target": target}


def all_zeros_same(rng):
    return {"s": "0" * N, "target": "0" * N}


def lone_one_at_end(rng):
    return {"s": "0" * N, "target": "0" * (N - 1) + "1"}
