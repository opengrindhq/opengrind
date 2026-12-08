"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_values(rng):
    # Wide values and a long pattern: most windows fail early, so the scan has to be quick.
    nums = [rng.int(1, 10**9) for _ in range(N)]
    pattern = [rng.int(-1, 1) for _ in range(rng.int(1, N - 1))]
    return {"nums": nums, "pattern": pattern}


def zigzag_values(rng):
    # Values alternate between a low band and a high band, so an up-down pattern matches many windows.
    nums = [rng.int(1, 400_000_000) if i % 2 == 0 else rng.int(600_000_000, 1_000_000_000) for i in range(N)]
    pattern = [1 if k % 2 == 0 else -1 for k in range(rng.int(3, 21))]
    return {"nums": nums, "pattern": pattern}


def small_values(rng):
    # Only three values, so flat steps are everywhere and the pattern's zeros matter.
    nums = [rng.int(1, 3) for _ in range(N)]
    pattern = [rng.int(-1, 1) for _ in range(rng.int(2, 6))]
    return {"nums": nums, "pattern": pattern}
