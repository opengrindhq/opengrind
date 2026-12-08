"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _session(n, blacklist, picks):
    return {
        "calls": ["Solution"] + ["pick"] * picks,
        "inputs": [[n, blacklist, len(blacklist)]] + [[] for _ in range(picks)],
    }


def remap_trap(rng):
    # Blacklisted 1 sits below the range size 3, and blacklisted 3 sits just above it.
    return _session(5, [1, 3], 120)


def fallback_trap(rng):
    # Two of the three values are blacklisted, so a draw that falls back to 0 is always wrong.
    return _session(3, [0, 2], 120)


def all_but_one(rng):
    # One free value out of 100,000: a draw-until-free loop needs about 100,000 draws per pick.
    n = 100_000
    free = rng.int(0, n - 1)
    blacklist = [v for v in range(n) if v != free]
    rng.shuffle(blacklist)
    return _session(n, blacklist, 20_000)


def random_large(rng):
    n = 1_000_000
    return _session(n, rng.sample(range(n), 100_000), 20_000)


def random_small(rng):
    n = rng.int(2, 40)
    k = rng.int(0, n - 1)
    return _session(n, rng.sample(range(n), k), 30)
