"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_pairs(rng):
    # Each random value comes with its partner, so the list is full of pairs in a random order.
    k = rng.int(500_000_000, 1_000_000_000)
    nums = []
    for _ in range(N // 2):
        x = rng.int(1, k - 1)
        nums.append(x)
        nums.append(k - x)
    rng.shuffle(nums)
    return {"nums": nums, "k": k}


def repeat_heavy(rng):
    # Only three distinct values, so most of the pairs come from heavy repetition.
    return {"nums": [rng.int(1, 3) for _ in range(N)], "k": 4}


def sorted_run(rng):
    # Every value from 1 to N appears once, in random order, and k is one more than N.
    nums = [i + 1 for i in range(N)]
    rng.shuffle(nums)
    return {"nums": nums, "k": N + 1}
