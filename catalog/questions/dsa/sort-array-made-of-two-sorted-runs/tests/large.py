N = 10_000


def random_split(rng):
    cut = rng.int(1, N - 1)
    first = sorted([rng.int(1, 1_000_000_000) for _ in range(cut)])
    second = sorted([rng.int(1, 1_000_000_000) for _ in range(N - cut)])
    return {"arr": first + second}


def split_extremes(rng):
    # Two runs of equal size: the first all at the top value, the second all at the bottom.
    return {"arr": [1_000_000_000] * (N // 2) + [1] * (N // 2)}


def lone_first(rng):
    # One value in front of a long sorted run.
    rest = sorted([rng.int(1, 10_000) for _ in range(N - 1)])
    return {"arr": [rng.int(1, 1_000_000_000)] + rest}
