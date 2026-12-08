"""Generators for the medium and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _random_queries(rng, n, count):
    out = []
    for _ in range(count):
        left = rng.int(0, n - 1)
        out.append([left, rng.int(left, n - 1), rng.int(1, 5)])
    return out


def medium_random(rng):
    n = 300
    return {"nums": [rng.int(0, 10) for _ in range(n)], "queries": _random_queries(rng, n, 300)}


def large_full_ranges(rng):
    # Every element is at the largest value, and every query covers the whole array with the largest amount.
    return {"nums": [500_000] * N, "queries": [[0, N - 1, 5] for _ in range(N)]}


def large_small_values(rng):
    return {"nums": [rng.int(0, 50) for _ in range(N)], "queries": _random_queries(rng, N, N)}


def large_impossible(rng):
    # Random values up to the limit against random ranges: most elements are not covered enough.
    return {"nums": [rng.int(0, 500_000) for _ in range(N)], "queries": _random_queries(rng, N, N)}


def large_single_cover(rng):
    # Every element needs exactly one unit, and each query covers one element, in shuffled order.
    order = list(range(N))
    rng.shuffle(order)
    return {"nums": [1] * N, "queries": [[p, p, 1] for p in order]}


def large_full_range_middle(rng):
    # Every query covers the whole array with a random amount, so the answer lands somewhere in the middle.
    return {"nums": [rng.int(0, 200_000) for _ in range(N)], "queries": [[0, N - 1, rng.int(1, 5)] for _ in range(N)]}
