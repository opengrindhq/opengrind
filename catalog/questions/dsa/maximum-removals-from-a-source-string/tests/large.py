"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 3_000


def random_letters(rng):
    source = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    kept = sorted(rng.sample(range(N), N // 2))
    pattern = "".join(source[i] for i in kept)
    targets = sorted(rng.sample(range(N), N // 2))
    return {"source": source, "pattern": pattern, "target_indices": targets}


def all_same(rng):
    # One letter throughout: the pattern uses every position, so nothing can go.
    return {"source": "a" * N, "pattern": "a" * N, "target_indices": list(range(N))}


def abc_cycle(rng):
    # Letters a, b and c in turn; the pattern is a random third of the positions, and every third index is a target.
    source = "abc" * (N // 3)
    kept = sorted(rng.sample(range(N), N // 3))
    pattern = "".join(source[i] for i in kept)
    return {"source": source, "pattern": pattern, "target_indices": list(range(0, N, 3))}
