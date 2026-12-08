# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def random_max(rng):
    vals = rng.sample(list(range(-10000, 10001)), 2000)
    return {'values': vals, 'target': vals[rng.int(0, 1999)]}


def sorted_max(rng):
    vals = [i * 10 - 10000 for i in range(2000)]
    return {'values': vals, 'target': vals[rng.int(0, 1999)]}


def shuffled_max(rng):
    vals = rng.sample(list(range(-10000, 10001)), 2000)
    return {'values': vals, 'target': vals[0]}
