N = 100_000


def random_pair(rng):
    a = [rng.int(-10_000, 10_000) for _ in range(N)]
    b = list(a)
    rng.shuffle(b)
    return {"a": a, "b": b}


def all_zeros(rng):
    return {"a": [0] * N, "b": [0] * N}


def alternating(rng):
    # Both arrays swing between 10,000 and -10,000 in opposite phase, so many splits work.
    a = [10_000 if i % 2 == 0 else -10_000 for i in range(N)]
    b = [-10_000 if i % 2 == 0 else 10_000 for i in range(N)]
    return {"a": a, "b": b}
