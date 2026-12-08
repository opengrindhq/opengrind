"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_short_spans(rng):
    offers = []
    for _ in range(N):
        start = rng.int(0, N - 1)
        end = min(N - 1, start + rng.int(0, 40))
        offers.append([start, end, rng.int(1, 1000)])
    return {"n": N, "offers": offers}


def single_houses(rng):
    # One offer per house, every one at the top price: the answer is the largest possible total.
    return {"n": N, "offers": [[i, i, 1000] for i in range(N)]}


def long_spans(rng):
    offers = []
    for _ in range(N):
        start = rng.int(0, N - 1)
        offers.append([start, rng.int(start, N - 1), rng.int(1, 1000)])
    return {"n": N, "offers": offers}
