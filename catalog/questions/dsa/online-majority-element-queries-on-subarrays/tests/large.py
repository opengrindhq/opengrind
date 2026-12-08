"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

N = 20_000
QUERIES = 10_000


def _stream(arr, queries):
    return {"calls": ["MajorityChecker"] + ["query"] * len(queries), "inputs": [[arr]] + queries}


def _query(rng, n, max_len):
    # A window of up to max_len positions, with a threshold that makes a value win only if it holds more than half.
    length = rng.int(1, min(n, max_len))
    left = rng.int(0, n - length)
    right = left + length - 1
    return [left, right, rng.int(length // 2 + 1, length)]


def large_blocks(rng):
    # Runs of one value, so short windows inside a run have a clear answer and windows across two runs do not.
    arr = []
    while len(arr) < N:
        arr += [rng.int(1, 20_000)] * rng.int(50, 400)
    arr = arr[:N]
    return _stream(arr, [_query(rng, N, 600) for _ in range(QUERIES)])


def large_random_values(rng):
    # Values spread over the whole range, so almost every window has no answer.
    arr = [rng.int(1, 20_000) for _ in range(N)]
    return _stream(arr, [_query(rng, N, N) for _ in range(QUERIES)])


def large_small_values(rng):
    # Only three values, so long windows often have one value well over half.
    arr = [rng.int(1, 3) for _ in range(N)]
    return _stream(arr, [_query(rng, N, N) for _ in range(QUERIES)])


def small_queries(rng):
    # A short array with a few queries, so the answers can be checked by hand.
    n = rng.int(1, 8)
    arr = [rng.int(1, 4) for _ in range(n)]
    queries = [_query(rng, n, n) for _ in range(rng.int(1, 4))]
    return _stream(arr, queries)
