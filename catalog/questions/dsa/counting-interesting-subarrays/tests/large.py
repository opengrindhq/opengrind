"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_odd_marked(rng):
    # Every value is odd, so with modulo 2 and k 1 every position is marked and the answer is large.
    nums = [2 * rng.int(0, 499999999) + 1 for _ in range(100000)]
    return {"nums": nums, "modulo": 2, "k": 1}


def random_marks(rng):
    # About one value in seven is marked, scattered at random.
    nums = [rng.int(1, 1000000000) for _ in range(100000)]
    return {"nums": nums, "modulo": 7, "k": 3}


def three_marks(rng):
    # Only three positions hold the value 10^9, the one a remainder of 0 marks when the modulus is 10^9.
    nums = [rng.int(1, 999999999) for _ in range(100000)]
    for p in rng.sample(range(100000), 3):
        nums[p] = 1000000000
    return {"nums": nums, "modulo": 1000000000, "k": 0}
