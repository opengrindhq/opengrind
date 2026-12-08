"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_text(rng):
    s = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    a = "".join("ab"[rng.int(0, 1)] for _ in range(rng.int(2, 4)))
    b = "".join("ab"[rng.int(0, 1)] for _ in range(rng.int(3, 5)))
    return {"s": s, "a": a, "b": b, "k": rng.int(1, 50)}


def sparse_tail(rng):
    # Almost every position starts an `aa`, but the only `xq` is at the very end.
    s = "a" * (N - 2) + "xq"
    return {"s": s, "a": "aa", "b": "xq", "k": rng.int(2, 30)}
