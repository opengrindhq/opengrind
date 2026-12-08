# Generators for the large and random tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 200000


def random_row(rng):
    a = [rng.int(0, 1023) for _ in range(N)]
    b = [rng.int(0, 1000000000) for _ in range(N)]
    return {"a": a, "b": b, "k": rng.int(0, 1023)}


def full_row(rng):
    # Every A at the limit and every B at the limit: the largest possible answer.
    return {"a": [1023] * N, "b": [1000000000] * N, "k": 1023}


def sparse_row(rng):
    # A values are single bits, so the OR grows fast and the limit cuts many choices.
    a = [1 << rng.int(0, 9) for _ in range(N)]
    b = [rng.int(0, 1000000000) for _ in range(N)]
    return {"a": a, "b": b, "k": rng.int(0, 1023)}


def random_small(rng):
    n = rng.int(8, 12)
    a = [rng.int(0, 1023) for _ in range(n)]
    b = [rng.int(0, 100) for _ in range(n)]
    return {"a": a, "b": b, "k": rng.int(0, 1023)}
