"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def same_shift(rng):
    # Every position needs the same shift of 1. k is set so that exactly 100,000 moves reach shift 1.
    return {"s": "a" * 100000, "t": "b" * 100000, "k": 2600000}


def random_short_k(rng):
    # Random letters on both sides and a small k: far too few moves for the many different shifts.
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(100000))
    t = "".join(chr(97 + rng.int(0, 25)) for _ in range(100000))
    return {"s": s, "t": t, "k": 3000}


def random_big_k(rng):
    # Random letters on both sides with k at its limit: every shift has far more moves than it needs.
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(100000))
    t = "".join(chr(97 + rng.int(0, 25)) for _ in range(100000))
    return {"s": s, "t": t, "k": 1000000000}
