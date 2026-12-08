# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def big_pivot_middle(rng):
    left = [-(i + 1) for i in range(50000)]
    right = [i + 1 for i in range(49999)]
    rng.shuffle(right)
    return {"nums": left + [0] + right}


def big_decreasing(rng):
    return {"nums": [1000000000 - i for i in range(100000)]}


def big_shuffled(rng):
    vals = [i - 50000 for i in range(100000)]
    rng.shuffle(vals)
    return {"nums": vals}
