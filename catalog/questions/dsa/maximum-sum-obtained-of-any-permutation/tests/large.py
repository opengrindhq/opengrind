"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_full(rng):
    # Every number at the limit, and every request covers the whole list: the total far exceeds the modulus.
    return {"nums": [100_000] * N, "requests": [[0, N - 1] for _ in range(N)]}


def random_requests(rng):
    # Random numbers, and random ranges that may be short or long.
    nums = [rng.int(0, 100_000) for _ in range(N)]
    requests = []
    for _ in range(N):
        a, b = rng.int(0, N - 1), rng.int(0, N - 1)
        requests.append([min(a, b), max(a, b)])
    return {"nums": nums, "requests": requests}


def sparse_ranges(rng):
    # A few hundred short ranges over a long list, so most positions are covered by none.
    nums = [rng.int(0, 100_000) for _ in range(N)]
    requests = []
    for _ in range(300):
        start = rng.int(0, N - 1)
        requests.append([start, min(N - 1, start + rng.int(0, 3))])
    return {"nums": nums, "requests": requests}
