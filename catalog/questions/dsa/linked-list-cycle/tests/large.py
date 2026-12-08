"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 10_000


def _values(rng):
    return [rng.int(-100_000, 100_000) for _ in range(N)]


def long_straight(rng):
    # A full-length list whose last node has an empty link.
    return {"head": _values(rng)}


def long_loop_middle(rng):
    # A full-length list whose last node links back into the middle.
    return {"head": {"values": _values(rng), "tailTo": f"head[{rng.int(1, N - 2)}]"}}


def long_loop_head(rng):
    # A full-length list whose last node links back to the head.
    return {"head": {"values": _values(rng), "tailTo": "head[0]"}}
