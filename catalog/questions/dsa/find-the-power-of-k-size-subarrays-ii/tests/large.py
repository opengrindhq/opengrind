"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def long_runs(rng):
    # Very long climbs by one, with a rare jump of two to five. The largest value stays well under 10^6.
    value = rng.int(1, 1000)
    nums = [value]
    for _ in range(N - 1):
        value += rng.int(2, 5) if rng.int(1, 4000) <= 1 else 1
        nums.append(value)
    return {"nums": nums, "k": rng.int(3000, 9000)}


def small_values(rng):
    nums = [rng.int(1, 30) for _ in range(N)]
    return {"nums": nums, "k": rng.int(2, 6)}


def all_max(rng):
    return {"nums": [1000000] * N, "k": N}
