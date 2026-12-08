"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_with_repeats(rng):
    # Fifty values from 1 to 50 with plenty of repeats, plus one copy of each value from 1 to k placed
    # at random spots, so the collection can always be finished.
    k = rng.int(5, 12)
    nums = [rng.int(1, N) for _ in range(N)]
    spots = rng.sample(range(N), k)
    for value, pos in zip(range(1, k + 1), spots):
        nums[pos] = value
    return {"nums": nums, "k": k}


def permutation_at_limit(rng):
    # Every value from 1 to 50 exactly once, shuffled, with k large so the answer is long.
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return {"nums": nums, "k": rng.int(40, N)}
