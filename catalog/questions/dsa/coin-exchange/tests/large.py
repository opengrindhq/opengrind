# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def random_coin(rng):
    return {'coin': rng.int(100000000, 1000000000)}


def billion_coin(rng):
    return {'coin': 1000000000}


def near_limit_coin(rng):
    return {'coin': 999999999}
