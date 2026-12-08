"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_candies(rng):
    return {"candies": [rng.int(1, 100_000) for _ in range(N)], "k": rng.int(0, N)}


def distinct_shuffled(rng):
    # Every candy has its own flavor, up to the largest flavor value.
    values = list(range(1, N + 1))
    rng.shuffle(values)
    return {"candies": values, "k": rng.int(1, N // 2)}


def few_flavors(rng):
    # Only three flavors, so almost every candy repeats one.
    return {"candies": [rng.int(1, 3) for _ in range(N)], "k": rng.int(0, N)}
