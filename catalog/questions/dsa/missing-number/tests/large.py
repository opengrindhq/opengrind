"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10_000


def random_missing(rng):
    missing = rng.int(0, N)
    nums = [v for v in range(N + 1) if v != missing]
    rng.shuffle(nums)
    return {"nums": nums}


def missing_last(rng):
    # The largest possible value is the one absent.
    nums = list(range(N))
    rng.shuffle(nums)
    return {"nums": nums}


def missing_first(rng):
    # Zero is the one absent.
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return {"nums": nums}


def missing_middle(rng):
    nums = [v for v in range(N + 1) if v != N // 2]
    rng.shuffle(nums)
    return {"nums": nums}


def random_small(rng):
    n = rng.int(3, 40)
    missing = rng.int(0, n)
    nums = [v for v in range(n + 1) if v != missing]
    rng.shuffle(nums)
    return {"nums": nums}
