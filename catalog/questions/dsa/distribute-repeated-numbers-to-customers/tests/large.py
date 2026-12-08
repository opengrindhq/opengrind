"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_mid(rng):
    # Nine values, a few dozen copies each, and six customers: the answer changes from one seed to the next.
    values = rng.sample(list(range(1, 60)), 9)
    nums = []
    for v in values:
        nums += [v] * rng.int(1, 40)
    rng.shuffle(nums)
    return {"nums": nums, "quantity": [rng.int(1, 30) for _ in range(6)]}


def random_mix(rng):
    # The limits: fifty values with up to 2,000 copies each, and ten customers ordering up to 6,000 copies.
    nums = []
    for v in range(1, 51):
        nums += [v * 19] * rng.int(1, 2000)
    rng.shuffle(nums)
    return {"nums": nums, "quantity": [rng.int(1, 6000) for _ in range(10)]}


def even_stock(rng):
    # Fifty values with 2,000 copies each (100,000 items) and ten customers ordering 2,000 each.
    # Every customer can take one whole value, so the answer is true.
    nums = []
    for v in range(1, 51):
        nums += [v * 20] * 2000
    rng.shuffle(nums)
    return {"nums": nums, "quantity": [2000] * 10}


def skewed_stock(rng):
    # One value fills almost the whole list; the other forty-nine values appear once each.
    nums = [1] * 51000 + list(range(2, 51))
    rng.shuffle(nums)
    return {"nums": nums, "quantity": [rng.int(1, 3) for _ in range(10)]}
