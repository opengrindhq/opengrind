N = 100_000


def random_row(rng):
    values = [rng.int(1, 10_000) for _ in range(N)]
    return {"values": values, "limit": rng.int(N, 200_000)}


def random_tight(rng):
    values = [rng.int(1, 10_000) for _ in range(N)]
    return {"values": values, "limit": N}


def rising_max(rng):
    values = [1 + i * 9_999 // (N - 1) for i in range(N)]
    return {"values": values, "limit": 2 * N}


def equal_row(rng):
    return {"values": [10_000] * N, "limit": N}
