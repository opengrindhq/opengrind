"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def large_max_at_end(rng):
    vals = list(range(1, 100_001))
    return {"arr": vals, "k": 50_000}


def large_k_huge(rng):
    vals = list(range(1, 100_001))
    rng.shuffle(vals)
    return {"arr": vals, "k": 1_000_000_000}


def large_early_champion(rng):
    # 60001 beats a shuffled prefix, then holds on long enough to reach k before any larger value shows up
    small = list(range(1, 60_001))
    rng.shuffle(small)
    big = list(range(60_002, 100_001))
    return {"arr": small[:20_000] + [60_001] + small[20_000:] + big, "k": 30_000}
