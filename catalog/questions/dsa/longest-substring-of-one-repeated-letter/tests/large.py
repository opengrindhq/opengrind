"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_same(rng):
    n = 100000
    k = 100000
    return {
        "s": "a" * n,
        "query_characters": "a" * k,
        "query_indices": [rng.int(0, n - 1) for _ in range(k)],
    }


def random_edits(rng):
    n = 100000
    k = 100000
    s = "".join("abc"[rng.int(0, 2)] for _ in range(n))
    qc = "".join("abc"[rng.int(0, 2)] for _ in range(k))
    return {"s": s, "query_characters": qc, "query_indices": [rng.int(0, n - 1) for _ in range(k)]}


def toggled_run(rng):
    # One run of 100,000 letters; the middle letter flips on every edit, so the longest run keeps splitting and joining.
    n = 100000
    k = 100000
    return {
        "s": "a" * n,
        "query_characters": "".join("ba"[i % 2] for i in range(k)),
        "query_indices": [50000] * k,
    }


def small_random(rng):
    n = rng.int(1, 30)
    s = "".join("abc"[rng.int(0, 2)] for _ in range(n))
    k = rng.int(1, 20)
    qc = "".join("abc"[rng.int(0, 2)] for _ in range(k))
    return {"s": s, "query_characters": qc, "query_indices": [rng.int(0, n - 1) for _ in range(k)]}
