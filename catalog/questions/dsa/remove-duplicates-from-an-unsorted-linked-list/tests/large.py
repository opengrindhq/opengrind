N = 10_000


def random_list(rng):
    # Values from a small range, so many nodes repeat.
    return {'head': [rng.int(1, 3_000) for _ in range(N)]}


def distinct_list(rng):
    # Every value different, all within the value limit, in no particular order.
    return {'head': rng.sample(list(range(1, 100_001)), N)}


def few_values(rng):
    # Only five distinct values across the whole list.
    return {'head': [rng.int(1, 5) for _ in range(N)]}
