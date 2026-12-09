"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

LIMIT = 1000000000
CALLS = 10000


def _calls(val, others, rng):
    names = []
    for _ in others:
        names.append("to_be" if rng.int(0, 1) == 0 else "not_to_be")
    return {"calls": ["Expect"] + names, "inputs": [[val]] + [[o] for o in others]}


def many_calls(rng):
    val = 500000
    others = [val + rng.int(-2, 2) for _ in range(CALLS)]
    return _calls(val, others, rng)


def calls_at_limits(rng):
    val = -LIMIT
    pool = [-LIMIT, LIMIT, -LIMIT + 1, LIMIT - 1, 0]
    others = [pool[rng.int(0, 4)] if rng.int(0, 1) == 0 else rng.int(-LIMIT, LIMIT) for _ in range(CALLS)]
    return _calls(val, others, rng)
