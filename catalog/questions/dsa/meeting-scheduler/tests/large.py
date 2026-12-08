"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
BLOCK = 100_000


def _slots(rng, longest):
    # One slot per block of width 100,000, so the slots are in order and never overlap.
    out = []
    for i in range(N):
        base = i * BLOCK
        s = base + rng.int(0, 50_000)
        out.append([s, s + rng.int(1, longest)])
    return out


def random_slots(rng):
    return {"slots1": _slots(rng, 40_000), "slots2": _slots(rng, 40_000), "duration": rng.int(1, 30_000)}


def shuffled_slots(rng):
    a = _slots(rng, 40_000)
    b = _slots(rng, 40_000)
    rng.shuffle(a)
    rng.shuffle(b)
    return {"slots1": a, "slots2": b, "duration": rng.int(1, 30_000)}


def tight_slots(rng):
    # Every slot is at most 10 minutes long, and the meeting needs 50, so no meeting fits.
    a = _slots(rng, 10)
    b = _slots(rng, 10)
    return {"slots1": a, "slots2": b, "duration": 50}
