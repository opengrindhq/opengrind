"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"color": [rng.int(0, 1) for _ in range(N)]}


def near_alternating(rng):
    # Houses alternate, then a thousand random houses are flipped, so the answer is not trivial.
    color = [i % 2 for i in range(N)]
    for i in rng.sample(list(range(N)), 1000):
        color[i] = 1 - color[i]
    return {"color": color}


def all_blue_max(rng):
    # Every house blue at the largest size.
    return {"color": [1] * N}
