"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence.
Expected outputs are computed by the build, never written here."""


def _session(arr, queries):
    return {"calls": ["RangeFreqQuery"] + ["query"] * len(queries),
            "inputs": [[arr]] + [[left, right, value] for left, right, value in queries]}


def _random_queries(rng, count, low, high):
    queries = []
    for _ in range(count):
        left = rng.int(0, 99999)
        right = rng.int(left, 99999)
        queries.append((left, right, rng.int(low, high)))
    return queries


def random_session(rng):
    # A full-size array of random values, with 10,000 queries over random ranges.
    arr = [rng.int(1, 10000) for _ in range(100000)]
    return _session(arr, _random_queries(rng, 10000, 1, 10000))


def one_value(rng):
    # Every position holds the same value, and the queries ask about that value and one that never appears.
    arr = [7] * 100000
    queries = _random_queries(rng, 5000, 7, 7) + _random_queries(rng, 5000, 8, 8)
    return _session(arr, queries)


def few_values(rng):
    # Only three values appear, so each one has a very long list of positions.
    arr = [rng.int(1, 3) for _ in range(100000)]
    return _session(arr, _random_queries(rng, 10000, 1, 3))
