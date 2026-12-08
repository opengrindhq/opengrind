"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def big_shuffle(rng):
    current = list(range(1, N + 1))
    desired = list(current)
    rng.shuffle(desired)
    return {"current": current, "desired": desired}


def big_no_answer(rng):
    current = [rng.int(1, 1_000_000_000) for _ in range(N)]
    desired = list(current)
    desired[rng.int(0, N - 1)] = 0
    return {"current": current, "desired": desired}


def big_rotation(rng):
    k = rng.int(1, N - 1)
    current = list(range(N))
    desired = current[k:] + current[:k]
    return {"current": current, "desired": desired}
