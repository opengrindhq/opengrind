"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_wide(rng):
    return {"nums": [rng.int(1, 10**9) for _ in range(N)]}


def random_narrow(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)]}


def all_pairs_fit(rng):
    # Half the values are small (at most 4 * 10^6) and half are at least 8 * 10^6, so every small value
    # can pair with a partner: the answer is every index.
    small = [rng.int(1, 4_000_000) for _ in range(N // 2)]
    big = [rng.int(8_000_000, 10**9) for _ in range(N // 2)]
    nums = small + big
    rng.shuffle(nums)
    return {"nums": nums}
