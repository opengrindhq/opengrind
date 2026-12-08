"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000
LOW = -1_000_000
HIGH = 1_000_000


def random_intervals(rng):
    # Starts are spread across the whole range, and each interval is a short stretch past its start.
    starts = rng.sample(range(LOW, HIGH + 1), N)
    return {"intervals": [[s, min(s + rng.int(0, 2000), HIGH)] for s in starts]}


def wide_spans(rng):
    # Long intervals, so an end often lands far beyond most starts and the answer is -1 for many of them.
    starts = rng.sample(range(0, HIGH), N)
    return {"intervals": [[s, rng.int(s, HIGH)] for s in starts]}


def chained_shuffled(rng):
    # Each interval ends exactly where the next one starts, and the list is shuffled so the order gives nothing away.
    items = [[i * 50, i * 50 + 50] for i in range(N)]
    rng.shuffle(items)
    return {"intervals": items}
