"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _pairs_of(rng, nums):
    # Pairs of neighbours, each listed in a random order, and the pairs themselves shuffled.
    pairs = []
    for i in range(len(nums) - 1):
        a, b = nums[i], nums[i + 1]
        pairs.append([a, b] if rng.int(0, 1) == 0 else [b, a])
    rng.shuffle(pairs)
    return {"adjacent_pairs": pairs}


def random_chain(rng):
    # Random distinct values across the whole allowed range, in a random row.
    nums = rng.sample(list(range(-100000, 100001)), N)
    return _pairs_of(rng, nums)


def increasing_line(rng):
    # A run of consecutive values, read in order.
    start = rng.int(-100000, 1)
    nums = list(range(start, start + N))
    return _pairs_of(rng, nums)


def zigzag_line(rng):
    # Negative and positive values alternate, so every neighbour pair spans zero.
    negatives = rng.sample(list(range(-100000, 0)), N // 2)
    positives = rng.sample(list(range(1, 100001)), N // 2)
    nums = []
    for a, b in zip(negatives, positives):
        nums.append(a)
        nums.append(b)
    return _pairs_of(rng, nums)
