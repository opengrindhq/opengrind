"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def random_full(rng):
    return {"code": [rng.int(1, 100) for _ in range(N)], "k": rng.int(-(N - 1), N - 1)}


def max_forward(rng):
    # The largest positive key: every entry sums almost the whole list.
    return {"code": [rng.int(1, 100) for _ in range(N)], "k": N - 1}


def max_back(rng):
    # The largest negative key: every entry sums almost the whole list, going backward.
    return {"code": [rng.int(1, 100) for _ in range(N)], "k": -(N - 1)}
