"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _friends(rng, pairs, last=False):
    # last=True asks about the friend who arrives last, so every earlier friend is handled first.
    latest = max(pairs)
    rng.shuffle(pairs)
    target = rng.int(0, len(pairs) - 1) if not last else pairs.index(latest)
    return {"times": [[a, b] for a, b in pairs], "target_friend": target}


def mid_random(rng):
    arrivals = rng.sample(range(1, 301), 40)
    return _friends(rng, [(a, rng.int(a + 1, 400)) for a in arrivals])


def dense_overlap(rng):
    # Ten thousand friends, all present at the same time in the middle of the day.
    arrivals = rng.sample(range(1, 50_001), 10_000)
    return _friends(rng, [(a, rng.int(60_000, 100_000)) for a in arrivals], last=True)


def random_wide(rng):
    arrivals = rng.sample(range(1, 99_999), 10_000)
    return _friends(rng, [(a, rng.int(a + 1, 100_000)) for a in arrivals], last=True)


def alternating(rng):
    # Each friend overlaps the next arrival but not the one after, so the chairs keep swapping.
    return _friends(rng, [(9 * i + 1, 9 * i + 13) for i in range(10_000)])
