"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def small_random(rng):
    n = rng.int(1, 5)
    m = rng.int(n, 12)
    nums = [rng.int(0, 3) for _ in range(n)]
    change_indices = [rng.int(1, n) for _ in range(m)]
    return {"nums": nums, "change_indices": change_indices}


def max_covering(rng):
    # 1000 positions, each listed at least once among 2000 seconds, with small decrement counts.
    n, m = 1000, 2000
    change_indices = list(range(1, n + 1)) + [rng.int(1, n) for _ in range(m - n)]
    rng.shuffle(change_indices)
    nums = [rng.int(0, 2) for _ in range(n)]
    return {"nums": nums, "change_indices": change_indices}


def max_missing(rng):
    # The last position is never listed, so the answer is -1.
    n, m = 2000, 2000
    nums = [rng.int(0, 5) for _ in range(n)]
    change_indices = [rng.int(1, n - 1) for _ in range(m)]
    return {"nums": nums, "change_indices": change_indices}


def max_huge(rng):
    # Every position is listed once, but the values are far too large to finish in time.
    n, m = 2000, 2000
    nums = [rng.int(999000000, 10**9) for _ in range(n)]
    nums[0] = 10**9
    change_indices = list(range(1, n + 1))
    return {"nums": nums, "change_indices": change_indices}
