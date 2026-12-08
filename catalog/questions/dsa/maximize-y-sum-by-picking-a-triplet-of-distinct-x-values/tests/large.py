"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_mix(rng):
    x = [rng.int(-10_000, 10_000) for _ in range(N)]
    y = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"x": x, "y": y}


def all_same_x(rng):
    # Every entry shares one x-value, so no triplet exists and the answer is -1.
    return {"x": [7] * N, "y": [rng.int(-10_000, 10_000) for _ in range(N)]}


def few_x(rng):
    # Only five x-values, so each one's best y decides the answer.
    return {"x": [rng.int(0, 4) for _ in range(N)], "y": [rng.int(-10_000, 10_000) for _ in range(N)]}
