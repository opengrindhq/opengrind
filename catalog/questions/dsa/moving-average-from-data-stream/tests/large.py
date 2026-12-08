"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence.
Expected outputs are computed by the build, never written here."""

CALLS = 10_000


def _stream(size, values):
    return {"calls": ["MovingAverage"] + ["next"] * len(values), "inputs": [[size]] + [[v] for v in values]}


def random_stream(rng):
    return _stream(rng.int(1, 10_000), [rng.int(-100_000, 100_000) for _ in range(CALLS)])


def full_window(rng):
    # Every value at the limit, with the window at its largest size.
    return _stream(10_000, [100_000] * CALLS)


def swings(rng):
    # Values swing between the two limits, so each average moves a lot.
    return _stream(9_999, [100_000 if i % 2 == 0 else -100_000 for i in range(CALLS)])
