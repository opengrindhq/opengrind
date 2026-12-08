"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 30_000


def _values(rng, count):
    return [rng.int(1, 100_000) for _ in range(count)]


def large_shared(rng):
    # List A has the full 30,000 nodes. List B has 10,000 of its own, then joins A at a node from 10,000 on.
    k = rng.int(10_000, N - 1)
    return {"head_a": _values(rng, N), "head_b": {"values": _values(rng, 10_000), "tailTo": f"head_a[{k}]"}}


def large_disjoint(rng):
    # Two full-length lists that share no node, though their values repeat.
    return {"head_a": _values(rng, N), "head_b": _values(rng, N)}
