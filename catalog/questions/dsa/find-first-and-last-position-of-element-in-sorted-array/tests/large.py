"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_sorted(rng):
    values = sorted(rng.int(-1000, 1000) for _ in range(N))
    target = values[rng.int(0, N - 1)]
    return {"nums": values, "target": target}


def all_at_limit(rng):
    return {"nums": [10**9] * N, "target": 10**9}


def even_only(rng):
    # Every value is even, so the odd target is never there.
    values = sorted(2 * rng.int(-500_000_000, 500_000_000) for _ in range(N))
    return {"nums": values, "target": 7}
