"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def pairs_outlier(rng):
    # Special numbers come in cancelling pairs, so their sum is 0; the zero is the sum element.
    nums = []
    for _ in range(49999):
        v = rng.int(1, 1000)
        nums.append(v)
        nums.append(-v)
    nums.append(0)
    nums.append(rng.int(-1000, 1000))
    rng.shuffle(nums)
    return {"nums": nums}


def extremes(rng):
    # Largest and smallest values in cancelling pairs, then the sum element 0 and the outlier 1000.
    return {"nums": [1000, -1000] * 49999 + [0, 1000]}


def zeros_outlier(rng):
    return {"nums": [0] * 99999 + [-777]}
