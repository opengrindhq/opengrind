"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**9


def random_lines(rng):
    return {
        "n": LIMIT,
        "m": LIMIT,
        "h_bars": rng.sample(range(2, LIMIT + 2), 100),
        "v_bars": rng.sample(range(2, LIMIT + 2), 100),
    }


def full_stretches(rng):
    h_start = rng.int(2, 10**8)
    v_start = rng.int(2, 10**8)
    return {
        "n": LIMIT,
        "m": LIMIT,
        "h_bars": list(range(h_start, h_start + 100)),
        "v_bars": list(range(v_start, v_start + 100)),
    }


def shuffled_stretches(rng):
    h_start = rng.int(2, 10**8)
    v_start = rng.int(2, 10**8)
    h_bars = list(range(h_start, h_start + 100))
    v_bars = list(range(v_start, v_start + 100))
    rng.shuffle(h_bars)
    rng.shuffle(v_bars)
    return {"n": LIMIT, "m": LIMIT, "h_bars": h_bars, "v_bars": v_bars}
