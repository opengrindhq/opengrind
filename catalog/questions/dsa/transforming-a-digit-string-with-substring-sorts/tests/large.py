"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def sorted_piece(rng):
    # Random digits, then one long stretch of t is sorted: the answer is yes.
    s = [rng.int(0, 9) for _ in range(N)]
    t = list(s)
    t[10_000:90_000] = sorted(t[10_000:90_000])
    return {"s": "".join(str(d) for d in s), "t": "".join(str(d) for d in t)}


def shuffled(rng):
    # Random digits, and t is a random rearrangement of them.
    s = [rng.int(0, 9) for _ in range(N)]
    t = list(s)
    rng.shuffle(t)
    return {"s": "".join(str(d) for d in s), "t": "".join(str(d) for d in t)}


def halves(rng):
    # All the 9s, then all the 0s, must become all the 0s, then all the 9s: one sort of the whole string.
    return {"s": "9" * 50_000 + "0" * 50_000, "t": "0" * 50_000 + "9" * 50_000}
