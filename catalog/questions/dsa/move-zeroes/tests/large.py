"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
LOW = -2_147_483_648
HIGH = 2_147_483_647


def random_max(rng):
    return {"nums": [rng.int(LOW, HIGH) if rng.int(0, 1) else 0 for _ in range(N)]}


def mostly_zeros_max(rng):
    values = [0] * (N - 10) + [rng.int(LOW, HIGH) for _ in range(10)]
    rng.shuffle(values)
    return {"nums": values}


def alternating_max(rng):
    return {"nums": [0 if i % 2 == 0 else i // 2 + 1 for i in range(N)]}
