"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

PAIRS = 49_999
TOP = 100_000


def random_pairs(rng):
    # Random values, each twice, plus one more value that appears once, at a random place in the order.
    values = rng.sample(list(range(TOP + 1)), PAIRS + 1)
    single = values[0]
    nums = []
    for value in values[1:]:
        nums.append(value)
        nums.append(value)
    nums.append(single)
    nums.sort()
    return {"nums": nums}


def single_last(rng):
    # Pairs from the bottom of the range up, and the single value at the top limit.
    nums = []
    for i in range(PAIRS):
        nums.append(2 * i)
        nums.append(2 * i)
    nums.append(TOP)
    return {"nums": nums}


def single_middle(rng):
    # Even values, every one twice except a single value picked at random.
    values = [2 * i for i in range(PAIRS + 1)]
    single = values[rng.int(0, PAIRS)]
    nums = []
    for value in values:
        if value == single:
            nums.append(value)
        else:
            nums.append(value)
            nums.append(value)
    return {"nums": nums}
