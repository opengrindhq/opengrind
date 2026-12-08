"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def matched_pairs(rng):
    # Every pair from the front sums to 1001, so all 50 operations match.
    nums = []
    for _ in range(50):
        x = rng.int(1, 1000)
        nums.append(x)
        nums.append(1001 - x)
    return {"nums": nums}


def one_off_tail(rng):
    # The first 49 pairs sum to 1001. The last pair sums to 1000, so the run stops after 49.
    nums = []
    for _ in range(49):
        x = rng.int(1, 1000)
        nums.append(x)
        nums.append(1001 - x)
    x = rng.int(1, 999)
    nums.append(x)
    nums.append(1000 - x)
    return {"nums": nums}
