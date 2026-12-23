"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 500_000


def random_meetings(rng):
    # Every start is different, and each meeting lasts a random stretch of up to 40 time units.
    starts = rng.sample(range(LIMIT), N)
    return {"n": 100, "meetings": [[s, min(LIMIT, s + rng.int(1, 40))] for s in starts]}


def short_meetings(rng):
    # Most meetings are one to three units long, so rooms free up quickly.
    starts = rng.sample(range(LIMIT), N)
    return {"n": 100, "meetings": [[s, min(LIMIT, s + rng.int(1, 3))] for s in starts]}


def one_room(rng):
    # One room for every meeting: every meeting after the first waits.
    starts = rng.sample(range(LIMIT), N)
    return {"n": 1, "meetings": [[s, min(LIMIT, s + rng.int(1, 500))] for s in starts]}


def long_meetings(rng):
    # Every meeting runs to the last time unit, so meetings queue up and finish times pass 32 bits.
    starts = rng.sample(range(N), N)
    return {"n": 5, "meetings": [[s, LIMIT] for s in starts]}
