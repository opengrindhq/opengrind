"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

Each one starts from a hidden array arr and a hidden k, writes arr minus k and arr plus k, and shuffles them,
so an answer always exists."""

N = 1000
LIMIT = 10 ** 9


def _shuffled_pairs(rng, arr, k):
    nums = [a - k for a in arr] + [a + k for a in arr]
    rng.shuffle(nums)
    return {"nums": nums}


def random_pairs(rng):
    k = rng.int(1, 100_000_000)
    arr = [rng.int(k + 1, LIMIT - k) for _ in range(N)]
    return _shuffled_pairs(rng, arr, k)


def top_values(rng):
    k = rng.int(1, 1000)
    arr = [rng.int(LIMIT - 1_000_000, LIMIT - k) for _ in range(N)]
    return _shuffled_pairs(rng, arr, k)


def small_values(rng):
    arr = [rng.int(2, 30) for _ in range(N)]
    return _shuffled_pairs(rng, arr, 1)
