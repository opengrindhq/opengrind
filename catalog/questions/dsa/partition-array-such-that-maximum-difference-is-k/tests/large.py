"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_spread(rng):
    # Random values across the whole range, with a small k: many groups, no shortcut.
    return {"nums": [rng.int(0, 100_000) for _ in range(N)], "k": rng.int(0, 2_000)}


def every_value_once(rng):
    # Every value from 0 to 99,999 exactly once, in shuffled order.
    nums = list(range(N))
    rng.shuffle(nums)
    return {"nums": nums, "k": 1}


def two_far_ends(rng):
    # Half the numbers are 0 and half are 100,000, with k one short of the full spread.
    nums = [0] * (N // 2) + [100_000] * (N // 2)
    rng.shuffle(nums)
    return {"nums": nums, "k": 99_999}
