"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _stream(times):
    return {"calls": ["RecentCounter"] + ["ping"] * len(times), "inputs": [[]] + [[t] for t in times]}


def consecutive_pings(rng):
    # 10,000 requests one millisecond apart: each window fills up with a long run of requests.
    return _stream(list(range(1, 10_001)))


def spread_pings(rng):
    # 10,000 requests spaced 100,000 milliseconds apart: only the newest request is ever in range.
    return _stream([i * 100_000 for i in range(1, 10_001)])


def random_pings(rng):
    # Random times up to 10^9, kept strictly increasing by dropping repeats.
    times = sorted(set(rng.int(1, 1_000_000_000) for _ in range(10_000)))
    return _stream(times)
