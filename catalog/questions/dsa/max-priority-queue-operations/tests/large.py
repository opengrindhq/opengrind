"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_ops(rng):
    kinds = []
    values = []
    for _ in range(N):
        if rng.int(0, 2) == 0:
            kinds.append(2)
            values.append(0)
        else:
            kinds.append(1)
            values.append(rng.int(0, 1_000_000_000))
    return {"kinds": kinds, "values": values}


def fill_then_drain(rng):
    half = N // 2
    kinds = [1] * half + [2] * half
    values = [rng.int(0, 1_000_000_000) for _ in range(half)] + [0] * half
    return {"kinds": kinds, "values": values}
